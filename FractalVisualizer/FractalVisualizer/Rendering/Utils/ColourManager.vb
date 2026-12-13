Public Class ColouringManager
    Implements IDisposable

    Private ReadOnly LayersInternal As New List(Of RenderSettings)
    Private ReadOnly LayersLock As New Object()
    Private _version As Long = 0
    Private _disposed As Boolean = False

    Public Event SettingsChanged As EventHandler

    Public ReadOnly Property Version As Long
        Get
            SyncLock LayersLock
                Return _version
            End SyncLock
        End Get
    End Property

    'Returns a list copy containing the live layer settings.
    'Changing a setting raises SettingsChanged; changing this returned list does not alter the manager.
    Public ReadOnly Property Layers As List(Of RenderSettings)
        Get
            SyncLock LayersLock
                Return New List(Of RenderSettings)(LayersInternal)
            End SyncLock
        End Get
    End Property

    Public Function AddLayer(algorithm As ColouringAlgorithm) As RenderSettings
        If algorithm Is Nothing Then Throw New ArgumentNullException(NameOf(algorithm))
        Dim layer As New RenderSettings(algorithm)

        SyncLock LayersLock
            ThrowIfDisposed()
            LayersInternal.Add(layer)
            AddHandler layer.Changed, AddressOf Layer_Changed
            _version += 1
        End SyncLock

        RaiseEvent SettingsChanged(Me, EventArgs.Empty)
        Return layer
    End Function

    Public Sub RemoveLayer(layer As RenderSettings)
        If layer Is Nothing Then Return
        Dim removed As Boolean = False

        SyncLock LayersLock
            If _disposed Then Return
            removed = LayersInternal.Remove(layer)
            If removed Then
                RemoveHandler layer.Changed, AddressOf Layer_Changed
                _version += 1
            End If
        End SyncLock

        If removed Then RaiseEvent SettingsChanged(Me, EventArgs.Empty)
    End Sub

    Public Function GetLayersSnapshot() As List(Of RenderSettings)
        SyncLock LayersLock
            Dim result As New List(Of RenderSettings)
            For Each layer As RenderSettings In LayersInternal
                result.Add(layer.CreateSnapshot())
            Next
            Return result
        End SyncLock
    End Function

    Public Function RenderBitmap(context As RenderContext) As Bitmap
        If context Is Nothing Then Throw New ArgumentNullException(NameOf(context))

        Dim output(context.Width * context.Height - 1) As Integer
        Dim layerPixels(output.Length - 1) As Integer
        Dim layers As List(Of RenderSettings) = GetLayersSnapshot()

        For Each layer As RenderSettings In layers
            If Not layer.Enabled Then Continue For

            Array.Clear(layerPixels, 0, layerPixels.Length)
            layer.Algorithm.Render(context, layerPixels, layer)
            ColourBlender.BlendArrays(output, layerPixels, layer.BlendMode)
        Next

        Return BitmapWriter.CreateBitmap(output, context.Width, context.Height)
    End Function

    Private Sub Layer_Changed(sender As Object, e As EventArgs)
        SyncLock LayersLock
            If _disposed Then Return
            _version += 1
        End SyncLock
        RaiseEvent SettingsChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub ThrowIfDisposed()
        If _disposed Then Throw New ObjectDisposedException(NameOf(ColouringManager))
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        SyncLock LayersLock
            If _disposed Then Return
            _disposed = True
            For Each layer As RenderSettings In LayersInternal
                RemoveHandler layer.Changed, AddressOf Layer_Changed
            Next
            LayersInternal.Clear()
            _version += 1
        End SyncLock
    End Sub

End Class
