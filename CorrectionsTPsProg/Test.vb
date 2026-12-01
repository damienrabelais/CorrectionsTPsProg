Module Test

    Class Compte
        Private numero As String
        Private nomTitulaire As String
        Private solde As Double

        Public Sub New(ByVal nouvNumero As String, ByVal nouvNomTitulaire As String, ByVal nouvSolde As Double)
            numero = nouvNumero
            nomTitulaire = nouvNomTitulaire
            solde = nouvSolde
        End Sub

        Public Function GetSolde() As Double
            Return solde
        End Function

        Public Sub SetSolde(ByVal nouvSolde As Double)
            solde = nouvSolde
        End Sub



    End Class

    Sub Main()

        Dim c As Compte
        c = New Compte("454D454", "Toto", 1000)

        Console.WriteLine(c.GetSolde())

        c.SetSolde(-500000000)
        Console.WriteLine(c.GetSolde())

        Dim b As Compte



        Console.ReadLine()
    End Sub

End Module
