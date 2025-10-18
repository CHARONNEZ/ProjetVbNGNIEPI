Imports System.Collections
Public Class Form1
    Dim u As New Utilisateur()
    Private listeUtilisateurs As New ArrayList()
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
    Private Sub Tableau_Paint(sender As Object, e As PaintEventArgs) Handles Tableau.Paint
        Dim pen As New Pen(Color.Black, 2)
        e.Graphics.DrawLine(pen, 0, 0, 0, Tableau.Height)
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.BackColor = ColorTranslator.FromHtml("#87CEEB")
        entete.ForeColor = Color.White
        entete.BackColor = ColorTranslator.FromHtml("#87CEEB")

        Envoyer.BackColor = ColorTranslator.FromHtml("#87CEEB")
        Envoyer.ForeColor = Color.White

        Supprimer.BackColor = ColorTranslator.FromHtml("#FF0000")
        Supprimer.ForeColor = Color.White

        Tableau.BorderStyle = BorderStyle.None

        Tableau.ColumnCount = 5
        Tableau.Columns(0).Name = "Nom"
        Tableau.Columns(0).Name = "Nationalite"
        Tableau.Columns(0).Name = "Sexe"
        Tableau.Columns(0).Name = "Email"
        Tableau.Columns(0).Name = "Pwd"
    End Sub

    Private Sub Envoyer_Click(sender As Object, e As EventArgs) Handles Envoyer.Click

        If Nom.Text = "" Or Nationalite.Text = "" Or Masculin.Text = "" Or Email.Text = "" Then
            MsgBox("Hello veillez remplir tous les champs s'il vout plait")
        End If
        If Pwd.Text = Cpwd.Text Then

            If Feminin.Checked Then
                MsgBox("Hello madame " & Nom.Text & " Enregistrement reussi!")
                Dim u As New Utilisateur()
                u.Nom = Nom.Text
                u.Nationalite = Nationalite.Text
                u.Feminin = Feminin.Text
                u.Email = Email.Text
                u.Pwd = Pwd.Text

                listeUtilisateurs.Add(u)

                Tableau.Rows.Add(u.Nom, u.Nationalite, u.Feminin, u.Email, u.Pwd)
            Else
                MsgBox("Hello monsieur " & Nom.Text & " Enregistrement reussi!")
                Dim u As New Utilisateur()
                u.Nom = Nom.Text
                u.Nationalite = Nationalite.Text
                u.Masculin = Masculin.Text
                u.Email = Email.Text
                u.Pwd = Pwd.Text

                listeUtilisateurs.Add(u)

                Tableau.Rows.Add(u.Nom, u.Nationalite, u.Masculin, u.Email, u.Pwd)
            End If
            Nom.Clear()
            Nationalite.SelectedIndex = -1
            Feminin.Checked = False
            Masculin.Checked = False
            Email.Clear()
            Pwd.Clear()
            Cpwd.Clear()
        Else
            If Feminin.Checked Then
                MsgBox("Hello madame " & Nom.Text & " Enregistrement echoue! Verifiez votre mot de passe")
            Else
                MsgBox("Hello monsieur " & Nom.Text & " Enregistrement echoue! Verifiez votre mot de passe")
            End If
        End If





    End Sub

    Private Sub Tableau_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles Tableau.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = Tableau.Rows(e.RowIndex)

            ' Remplir les champs du formulaire
            Nom.Text = row.Cells(0).Value.ToString()
            Nationalite.Text = row.Cells(1).Value.ToString()
            If row.Cells(2).Value.ToString() = "F" Then
                Feminin.Checked = True
            Else
                Masculin.Checked = True
            End If
            Email.Text = row.Cells(3).Value.ToString()
            Pwd.Text = row.Cells(4).Value.ToString()
        End If

    End Sub

    Private Sub Modifier_Click(sender As Object, e As EventArgs) Handles Modifier.Click

        If Tableau.CurrentRow IsNot Nothing Then
            Dim index As Integer = Tableau.CurrentRow.Index

            ' Met à jour la ligne dans le DataGridView
            Tableau.Rows(index).Cells(0).Value = Nom.Text
            Tableau.Rows(index).Cells(1).Value = Nationalite.Text
            Tableau.Rows(index).Cells(2).Value = If(Feminin.Checked, "F", "M")
            Tableau.Rows(index).Cells(3).Value = Email.Text
            Tableau.Rows(index).Cells(4).Value = Pwd.Text

            ' Met aussi à jour dans l’ArrayList
            Dim u As Utilisateur = CType(listeUtilisateurs(index), Utilisateur)
            u.Nom = Nom.Text
            u.Nationalite = Nationalite.Text
            u.Sexe = If(Feminin.Checked, "F", "M")
            u.Email = Email.Text
            u.Pwd = Pwd.Text

            MessageBox.Show("Modification effectuée avec succès !")
        Else
            MessageBox.Show("Veuillez sélectionner une ligne à modifier.")
        End If

    End Sub

    Private Sub Supprimer_Click(sender As Object, e As EventArgs) Handles Supprimer.Click
        If Tableau.CurrentRow IsNot Nothing Then
            ' Récupérer l'objet lié à la ligne
            Dim user As Utilisateur = CType(Tableau.CurrentRow.DataBoundItem, Utilisateur)

            ' Supprimer de l'ArrayList
            listeUtilisateurs.Remove(user)
            ' Rafraîchir le DataGridView
            Tableau.DataSource = Nothing
            Tableau.DataSource = listeUtilisateurs
        End If
        Nom.Clear()
        Nationalite.SelectedIndex = -1
        Feminin.Checked = False
        Masculin.Checked = False
        Email.Clear()
        Pwd.Clear()
        Cpwd.Clear()
        MsgBox("Hello suppression reussite")
    End Sub

    Private Sub entete_Click(sender As Object, e As EventArgs) Handles entete.Click

    End Sub
End Class
