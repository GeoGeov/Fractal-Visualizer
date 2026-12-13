Public Class ColourBlender

    Public Shared Sub BlendArrays(
        destination As Integer(),
        source As Integer(),
        mode As BlendMode
    )
        If destination Is Nothing Then Throw New ArgumentNullException(NameOf(destination))
        If source Is Nothing Then Throw New ArgumentNullException(NameOf(source))
        If destination.Length <> source.Length Then Throw New ArgumentException("Pixel arrays must have equal lengths.")

        For i As Integer = 0 To destination.Length - 1
            If source(i) = 0 Then Continue For
            destination(i) = BlendPixel(destination(i), source(i), mode)
        Next
    End Sub

    Public Shared Function BlendPixel(backArgb As Integer, frontArgb As Integer, mode As BlendMode) As Integer
        Dim front As Color = Color.FromArgb(frontArgb)
        If front.A = 0 Then Return backArgb

        Dim back As Color = Color.FromArgb(backArgb)
        If back.A = 0 OrElse mode = BlendMode.Normal Then
            If back.A = 0 OrElse front.A = 255 Then Return frontArgb
            Return AlphaOver(back, front).ToArgb()
        End If

        Dim r As Integer
        Dim g As Integer
        Dim b As Integer

        Select Case mode
            Case BlendMode.Add
                r = Math.Min(255, back.R + front.R)
                g = Math.Min(255, back.G + front.G)
                b = Math.Min(255, back.B + front.B)
            Case BlendMode.Subtract
                r = Math.Max(0, back.R - front.R)
                g = Math.Max(0, back.G - front.G)
                b = Math.Max(0, back.B - front.B)
            Case BlendMode.Multiply
                r = CInt(back.R * front.R / 255.0)
                g = CInt(back.G * front.G / 255.0)
                b = CInt(back.B * front.B / 255.0)
            Case Else
                Return frontArgb
        End Select

        Return Color.FromArgb(Math.Max(back.A, front.A), r, g, b).ToArgb()
    End Function

    Private Shared Function AlphaOver(back As Color, front As Color) As Color
        Dim frontAlpha As Double = front.A / 255.0
        Dim backAlpha As Double = back.A / 255.0
        Dim outAlpha As Double = frontAlpha + backAlpha * (1.0 - frontAlpha)
        If outAlpha <= 0 Then Return Color.Transparent

        Dim r As Integer = CInt((front.R * frontAlpha + back.R * backAlpha * (1.0 - frontAlpha)) / outAlpha)
        Dim g As Integer = CInt((front.G * frontAlpha + back.G * backAlpha * (1.0 - frontAlpha)) / outAlpha)
        Dim b As Integer = CInt((front.B * frontAlpha + back.B * backAlpha * (1.0 - frontAlpha)) / outAlpha)
        Return Color.FromArgb(CInt(outAlpha * 255), r, g, b)
    End Function

    Public Shared Function Interpolate(first As Color, second As Color, amount As Double) As Color
        amount = Math.Max(0.0, Math.Min(1.0, amount))
        Dim a As Integer = CInt(first.A + (second.A - first.A) * amount)
        Dim r As Integer = CInt(first.R + (second.R - first.R) * amount)
        Dim g As Integer = CInt(first.G + (second.G - first.G) * amount)
        Dim b As Integer = CInt(first.B + (second.B - first.B) * amount)
        Return Color.FromArgb(a, r, g, b)
    End Function

End Class
