Public Class TransformationColouring
    Inherits ColouringAlgorithm

    Public Overrides ReadOnly Property Name As String
        Get
            Return "Transformation"
        End Get
    End Property

    Public Overrides Sub Render(
        context As RenderContext,
        pixels As Integer(),
        settings As RenderSettings
    )
        Dim colours As List(Of Color) = settings.TransformationColours
        If colours.Count = 0 Then Return

        For Each point As Fpoint In context.Points
            Dim x As Integer
            Dim y As Integer
            If Not context.TryWorldToScreen(point, x, y) Then Continue For
            If point.Transformation < 0 OrElse point.Transformation >= colours.Count Then Continue For

            pixels(y * context.Width + x) = colours(point.Transformation).ToArgb()
        Next
    End Sub

End Class
