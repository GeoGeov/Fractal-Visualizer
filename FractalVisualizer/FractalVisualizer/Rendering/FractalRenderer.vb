Imports System.Drawing
Imports System.Threading

Public Class FractalRenderer
    Implements IDisposable

    Public Event RenderCompleted As EventHandler(Of RenderCompletedEventArgs)
    Public Event RenderFailed As EventHandler(Of RenderFailedEventArgs)

    Private Class RenderRequest
        Public Store As PointStorage
        Public Viewport As ViewportBounds
        Public Width As Integer
        Public Height As Integer
        Public MaxIterations As Integer
        Public Version As Long
        Public SettingsVersion As Long
    End Class

    Private ReadOnly ViewCamera As Camera
    Private ReadOnly Colouring As ColouringManager
    Private ReadOnly StateLock As New Object()
    Private ReadOnly WorkerFinished As New ManualResetEventSlim(True)
    Private ReadOnly UIContext As SynchronizationContext

    Private PendingRequest As RenderRequest
    Private WorkerRunning As Boolean = False
    Private IsDisposed As Boolean = False
    Private RenderVersion As Long = 0
    Private LastRenderedTotal As Long = -1
    Private LastRenderedVersion As Long = -1
    Private LastSettingsVersion As Long = -1
    Private LastWidth As Integer = -1
    Private LastHeight As Integer = -1

    Public Property MaxIterations As Integer

    Public Sub New(camera As Camera, colouringManager As ColouringManager)
        If camera Is Nothing Then Throw New ArgumentNullException(NameOf(camera))
        If colouringManager Is Nothing Then Throw New ArgumentNullException(NameOf(colouringManager))

        ViewCamera = camera
        Colouring = colouringManager
        UIContext = SynchronizationContext.Current
        If UIContext Is Nothing Then
            Throw New InvalidOperationException("FractalRenderer must be created on the UI thread.")
        End If

        AddHandler Colouring.SettingsChanged, AddressOf Colouring_SettingsChanged
    End Sub

    Public Sub RequestRender(store As PointStorage, width As Integer, height As Integer)
        If store Is Nothing OrElse width <= 0 OrElse height <= 0 Then Return

        SyncLock StateLock
            If IsDisposed Then Return

            If width <> LastWidth OrElse height <> LastHeight Then
                LastWidth = width
                LastHeight = height
                RenderVersion += 1
            End If

            Dim viewport As ViewportBounds = GetViewport(width, height, ViewCamera.X, ViewCamera.Y, ViewCamera.Zoom)
            PendingRequest = New RenderRequest With {
                .Store = store,
                .Viewport = viewport,
                .Width = width,
                .Height = height,
                .MaxIterations = MaxIterations,
                .Version = RenderVersion,
                .SettingsVersion = Colouring.Version
            }

            If Not WorkerRunning Then
                WorkerRunning = True
                WorkerFinished.Reset()
                Task.Run(AddressOf RenderWorker)
            End If
        End SyncLock
    End Sub

    Private Sub RenderWorker()
        Try
            While True
                Dim request As RenderRequest = Nothing
                SyncLock StateLock
                    If IsDisposed Then
                        PendingRequest = Nothing
                        WorkerRunning = False
                        Return
                    End If
                    request = PendingRequest
                    If request Is Nothing Then
                        WorkerRunning = False
                        Return
                    End If
                    PendingRequest = Nothing
                End SyncLock

                Try
                    ProcessRequest(request)
                Catch ex As Exception
                    RaiseRenderError(request, ex)
                End Try
            End While
        Finally
            SyncLock StateLock
                WorkerRunning = False
                WorkerFinished.Set()
            End SyncLock
        End Try
    End Sub

    Private Sub ProcessRequest(request As RenderRequest)
        Dim latestTotal As Long = 0
        Dim points As List(Of Fpoint) = request.Store.GetSnapshot(latestTotal)

        Dim shouldRender As Boolean
        SyncLock StateLock
            If IsDisposed Then Return
            shouldRender = latestTotal <> LastRenderedTotal OrElse
                           request.Version <> LastRenderedVersion OrElse
                           request.SettingsVersion <> LastSettingsVersion
        End SyncLock
        If Not shouldRender Then Return

        Dim context As New RenderContext(points, request.Viewport, request.Width, request.Height, request.MaxIterations)
        Dim result As Bitmap = Nothing

        Try
            result = Colouring.RenderBitmap(context)

            SyncLock StateLock
                If IsDisposed OrElse request.Version <> RenderVersion Then Return
                LastRenderedTotal = latestTotal
                LastRenderedVersion = request.Version
                LastSettingsVersion = request.SettingsVersion
            End SyncLock

            PublishBitmap(request, result)
            result = Nothing
        Finally
            If result IsNot Nothing Then result.Dispose()
        End Try
    End Sub

    Private Sub PublishBitmap(request As RenderRequest, bitmap As Bitmap)
        UIContext.Post(
            Sub(state)
                Dim display As Boolean
                SyncLock StateLock
                    display = Not IsDisposed AndAlso request.Version = RenderVersion
                End SyncLock

                If Not display Then
                    bitmap.Dispose()
                    Return
                End If

                RaiseEvent RenderCompleted(Me, New RenderCompletedEventArgs(bitmap))
            End Sub,
            Nothing
        )
    End Sub

    Private Sub RaiseRenderError(request As RenderRequest, exception As Exception)
        UIContext.Post(
            Sub(state)
                SyncLock StateLock
                    If IsDisposed OrElse request.Version <> RenderVersion Then Return
                End SyncLock
                RaiseEvent RenderFailed(Me, New RenderFailedEventArgs(exception))
            End Sub,
            Nothing
        )
    End Sub

    Private Function GetViewport(width As Integer, height As Integer, cameraX As Double, cameraY As Double, zoom As Double) As ViewportBounds
        Dim scale As Double = Math.Min(width, height) * zoom
        If scale <= 0 OrElse Double.IsNaN(scale) OrElse Double.IsInfinity(scale) Then
            Throw New InvalidOperationException("Camera zoom must be a valid positive value.")
        End If

        Dim halfWidth As Double = width / (2.0 * scale)
        Dim halfHeight As Double = height / (2.0 * scale)
        Return New ViewportBounds(
            cameraX - halfWidth,
            cameraX + halfWidth,
            cameraY + halfHeight,
            cameraY - halfHeight
        )
    End Function

    Public Sub Invalidate()
        SyncLock StateLock
            If IsDisposed Then Return
            RenderVersion += 1
        End SyncLock
    End Sub

    Public Sub InvalidateComposition()
        Invalidate()
    End Sub

    Public Sub InvalidateLayers()
        Invalidate()
    End Sub

    Private Sub Colouring_SettingsChanged(sender As Object, e As EventArgs)
        InvalidateLayers()
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        SyncLock StateLock
            If IsDisposed Then Return
            IsDisposed = True
            PendingRequest = Nothing
        End SyncLock

        RemoveHandler Colouring.SettingsChanged, AddressOf Colouring_SettingsChanged
        WorkerFinished.Wait()
        WorkerFinished.Dispose()
    End Sub

End Class
