Public Class Transformation
    'Temp Vals
    Public TXExpression As ParsedExpression
    Public TYExpression As ParsedExpression
    Public Probability As Double
    Public Index As Integer

    Public Sub New(TempExpression As String, RelativeProbability As Double, i As Integer)
        Probability = RelativeProbability
        'Expect expression in form "x, y"
        Dim parts = TempExpression.Split({"$"c}, 2)
        If parts.Length = 2 Then
            TXExpression = New ParsedExpression(parts(0).Trim())
            TYExpression = New ParsedExpression(parts(1).Trim())
        Else
            'If only one expression provided, use it for both coordinates
            TXExpression = New ParsedExpression(TempExpression)
            TYExpression = New ParsedExpression(TempExpression)
        End If
        Index = i
    End Sub

    Public Function ApplyTransformation(Point As FPoint) As FPoint

        Dim NewPoint As FPoint

        Dim x As Double = TXExpression.Evaluate(Point.X, Point.Y)
        Dim y As Double = TYExpression.Evaluate(Point.X, Point.Y)

        NewPoint = New FPoint(x, y, Index, Point.Iteration + 1)


        Return NewPoint

    End Function
End Class
