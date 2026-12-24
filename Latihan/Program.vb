Imports System.Globalization

Module Program
    Sub Main()
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture
        Do
            Console.WriteLine()
            Console.WriteLine("Latihan VB.NET")
            Console.WriteLine("1. Kalkulator")
            Console.WriteLine("2. Predikat nilai")
            Console.WriteLine("3. Urutkan angka (bubble sort)")
            Console.WriteLine("0. Keluar")
            Dim pilihan = Tanya("Pilihan: ")
            If pilihan Is Nothing OrElse pilihan = "0" Then Exit Do
            Try
                Select Case pilihan
                    Case "1"
                        Dim a = Angka(Tanya("Angka pertama: "))
                        Dim operasi = Tanya("Operasi (+ - * /): ")
                        Dim b = Angka(Tanya("Angka kedua: "))
                        Console.WriteLine($"Hasil: {Hitung(a, operasi, b)}")
                    Case "2"
                        Console.WriteLine($"Predikat: {Predikat(Angka(Tanya("Nilai: ")))}")
                    Case "3"
                        Dim isi = Tanya("Angka, pisahkan dengan spasi: ")
                        Dim daftar = If(isi, "").Split(" "c, StringSplitOptions.RemoveEmptyEntries).Select(AddressOf Angka).ToArray()
                        Console.WriteLine($"Terurut: {String.Join(" ", Urutkan(daftar))}")
                    Case Else
                        Console.WriteLine("Pilihan tidak ada.")
                End Select
            Catch ex As ArgumentException
                Console.WriteLine(ex.Message)
            End Try
        Loop
    End Sub

    Private Function Tanya(teks As String) As String
        Console.Write(teks)
        Return Console.ReadLine()?.Trim()
    End Function

    Private Function Angka(teks As String) As Double
        Dim hasil As Double
        If Not Double.TryParse(teks, NumberStyles.Float, CultureInfo.InvariantCulture, hasil) Then
            Throw New ArgumentException("Masukkan angka. Gunakan titik untuk desimal.")
        End If
        Return hasil
    End Function
End Module
