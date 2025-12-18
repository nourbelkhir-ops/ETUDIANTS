Module Module2

    Public Structure Etudiant
            Dim nom As String
            Dim note As Double
            Dim prenom As String
        End Structure
        Public listeEtudiants As New List(Of Etudiant)
        Function ajouter(E As Etudiant)
            For Each et As Etudiant In listeEtudiants
                If et.nom = E.nom Then
                    MessageBox.Show("existe déjà")
                    Return False
                End If
            Next

            listeEtudiants.Add(E)
            MessageBox.Show("ajout terminé " & listeEtudiants.Count())
            Return True
        End Function

        Function existe(ch As String) As Boolean
            Dim test As Boolean = False
            For Each et As Etudiant In listeEtudiants
                If et.nom = ch Then
                    test = True
                End If
            Next
            Return test
        End Function

    End Module


