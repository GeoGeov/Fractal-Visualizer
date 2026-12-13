Public Class DensityColouring
    Inherits ColouringAlgorithm

    Public Overrides ReadOnly Property Name As String
        Get
            Return "Density"
        End Get
    End Property

    Public Overrides Sub Render(context As RenderContext, pixels As Integer(), settings As RenderSettings)
        'Density is deliberately recalculated from the current point snapshot.
        Dim counts(context.Width * context.Height - 1) As Integer
        Dim maximumCount As Integer = 0

        For Each point As Fpoint In context.Points
            Dim x As Integer
            Dim y As Integer
            If Not context.TryWorldToScreen(point, x, y) Then Continue For

            Dim index As Integer = y * context.Width + x
            counts(index) += 1
            If counts(index) > maximumCount Then maximumCount = counts(index)
        Next

        If maximumCount = 0 Then Return

        Dim denominator As Double = Math.Log(maximumCount + 1.0)
        For i As Integer = 0 To counts.Length - 1
            If counts(i) = 0 Then Continue For

            'Logarithmic scaling makes both sparse and dense pixels visible.
            Dim amount As Double = Math.Log(counts(i) + 1.0) / denominator
            pixels(i) = ColourBlender.Interpolate(
                settings.PrimaryColour,
                settings.SecondaryColour,
                amount
            ).ToArgb()
        Next
    End Sub

End Class
