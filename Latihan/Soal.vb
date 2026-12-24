Public Module Soal
    Public Function Hitung(a As Double, operasi As String, b As Double) As Double
        Select Case operasi
            Case "+" : Return a + b
            Case "-" : Return a - b
            Case "*" : Return a * b
            Case "/"
                If b = 0 Then Throw New ArgumentException("Tidak bisa dibagi nol.")
                Return a / b
            Case Else
                Throw New ArgumentException("Operasi harus +, -, *, atau /.")
        End Select
    End Function

    Public Function Predikat(nilai As Double) As String
        If nilai < 0 OrElse nilai > 100 Then Throw New ArgumentException("Nilai harus 0 sampai 100.")
        Select Case nilai
            Case Is >= 85 : Return "A"
            Case Is >= 70 : Return "B"
            Case Is >= 55 : Return "C"
            Case Is >= 40 : Return "D"
            Case Else : Return "E"
        End Select
    End Function

    Public Function Urutkan(angka As Double()) As Double()
        Dim hasil = DirectCast(angka.Clone(), Double())
        For i = 0 To hasil.Length - 2
            For j = 0 To hasil.Length - 2 - i
                If hasil(j) > hasil(j + 1) Then
                    Dim sementara = hasil(j)
                    hasil(j) = hasil(j + 1)
                    hasil(j + 1) = sementara
                End If
            Next
        Next
        Return hasil
    End Function
End Module
