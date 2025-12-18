Public Class Form1

    Private dgvEtudiants As Object
        Private Sub btnajouter_Click(sender As Object, e As EventArgs) Handles btnajouter.Click
            Dim nom As String
            Dim prenom As String
            Dim note As Double
            Dim etudiant As Etudiant

            nom = txtnom.Text.Trim()
            prenom = txtprenom.Text.Trim()
            ErrorProvider1.Clear()
            If nom = "" Then
                ErrorProvider1.SetError(txtnom, "Indiquer le nom .")

                Return
            End If
            If prenom = "" Then
                ErrorProvider1.SetError(txtprenom, "Indiquer le prénom.")

                Return
            End If
            If Not Double.TryParse(txtnote.Text.Trim(), note) Then ' bich netfa9ed ken note double w ila le
                ErrorProvider1.SetError(txtnote, "Introduire une note valide (nombre).")

                Return
            ElseIf note < 0 OrElse note > 20 Then
                ErrorProvider1.SetError(txtnote, "La note doit être entre 0 et 20.")

                Return
            Else
                ErrorProvider1.SetError(txtnote, "")
            End If


            etudiant.nom = nom
            etudiant.prenom = prenom
            etudiant.note = note
            ajouter(etudiant)

        End Sub
        Private Sub init()
            txtnote.ResetText()
            txtnom.Clear()
            txtprenom.Clear()
        End Sub
        Private Sub Txtnote_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Txtnote.KeyPress
            If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> "." Then
            e.Handled = True
        End If
        End Sub
        Private Sub btnafficher_Click(sender As Object, e As EventArgs) Handles btnafficher.Click
            dgvEtudiants0.Rows.Clear() 'vider le tableau avant d’y ajouter de nouvelles lignes.
            If listeEtudiants.Count = 0 Then
                MessageBox.Show("Aucun étudiant à afficher.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            For Each et As Etudiant In listeEtudiants
                dgvEtudiants0.Rows.Add(et.nom, et.prenom, et.note)
            Next
            init()
        End Sub

        Private Sub btnannuler_Click(sender As Object, e As EventArgs) Handles btnannuler.Click
            dgvEtudiants0.Rows.Clear()
        End Sub
    End Class

