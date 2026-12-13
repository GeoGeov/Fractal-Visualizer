Public Class FractalDefinition
    'have a list of transformations, and a cumulative probability for the fractal
    'to be passed for use in chaos game
    Public CumulativeProbability As Double
    Private Transformations As List(Of Transformation)
    Public ReadOnly Property Count As Integer
        Get
            Return Transformations.Count
        End Get
    End Property

    Public Sub New(transformations As List(Of Transformation))
        Me.Transformations = transformations
        cumulativeProbability = SumProbabilities()
    End Sub

    Private Function SumProbabilities() As Double
        Dim Sum As Double = 0
        For Each transform As Transformation In Transformations
            'check if negative throw error
            If transform.Probability < 0 Then
                Throw New ArgumentException("Probability cannot be less 0.")
            End If

            'check if probabilities NAN or Infinity throw error
            If Double.IsNaN(transform.Probability) OrElse Double.IsInfinity(transform.Probability) Then
                Throw New ArgumentException("Probability cannot be NaN or Infinity.")
            End If
            'else add to sum
            Sum += transform.Probability
        Next
        'return sum
        'sum validation 
        If Sum = 0 Then
            Throw New ArgumentException("Sum of probabilities cannot be 0.")
        End If
        If Double.IsNaN(Sum) OrElse Double.IsInfinity(Sum) Then
            Throw New ArgumentException("Sum of probabilities cannot be NaN or Infinity.")
        End If

        Return Sum

    End Function

    Public Function ChooseTransformation(rnd As Double) As Transformation
        'choose a transformation based on the random number and the cumulative probability
        Dim cumulative As Double = 0
        For Each transform As Transformation In Transformations
            cumulative += transform.Probability
            If rnd < cumulative Then
                Return transform
            End If
        Next

        'should never reach here if probabilities are valid and random number is in range
        Throw New ArgumentException("No transformation chosen. Check probabilities and random number.")
    End Function
End Class
