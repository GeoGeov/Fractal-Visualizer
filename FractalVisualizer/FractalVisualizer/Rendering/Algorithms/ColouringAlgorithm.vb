Public MustInherit Class ColouringAlgorithm

    Public MustOverride ReadOnly Property Name As String

    'Each algorithm writes into one temporary layer pixel array.
    'Transparent pixels are left as zero (ARGB 0).
    Public MustOverride Sub Render(context As RenderContext, pixels As Integer(), settings As RenderSettings)

End Class
