Public Class IterationColouring
    Inherits ColouringAlgorithm

    Public Overrides ReadOnly Property Name As String
        Get
            Return "Iteration"
        End Get
    End Property

    Public Overrides Sub Render(
        context As RenderContext,
        pixels As Integer(),
        settings As RenderSettings
    )
        Dim maximum As Double = Math.Max(1, context.MaxIteration)

        For Each point As Fpoint In context.Points
            Dim x As Integer
            Dim y As Integer
            If Not context.TryWorldToScreen(point, x, y) Then Continue For

            Dim amount As Double = Math.Max(0.0, Math.Min(1.0, point.Iteration / maximum))
            pixels(y * context.Width + x) = ColourBlender.Interpolate(
                settings.PrimaryColour,
                settings.SecondaryColour,
                amount
            ).ToArgb()
        Next
    End Sub

End Class
