Imports System.Drawing.Imaging
Imports System.Runtime.InteropServices

Public Class BitmapWriter

    Public Shared Function CreateBitmap(pixels As Integer(), width As Integer, height As Integer) As Bitmap
        If pixels Is Nothing Then Throw New ArgumentNullException(NameOf(pixels))
        If width <= 0 OrElse height <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(width))
        If pixels.Length <> width * height Then Throw New ArgumentException("Pixel array size does not match bitmap dimensions.")

        Dim bitmap As New Bitmap(width, height, PixelFormat.Format32bppArgb)
        Dim rect As New Rectangle(0, 0, width, height)
        Dim data As BitmapData = Nothing
        Dim completed As Boolean = False

        Try
            data = bitmap.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb)
            For y As Integer = 0 To height - 1
                Dim row(width - 1) As Integer
                Array.Copy(pixels, y * width, row, 0, width)
                Dim address As IntPtr = IntPtr.Add(data.Scan0, y * data.Stride)
                Marshal.Copy(row, 0, address, width)
            Next
            completed = True
        Finally
            If data IsNot Nothing Then bitmap.UnlockBits(data)
            If Not completed Then bitmap.Dispose()
        End Try

        Return bitmap
    End Function

End Class
