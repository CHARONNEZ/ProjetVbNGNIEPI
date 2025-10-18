<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Modifier = New System.Windows.Forms.Button()
        Me.Masculin = New System.Windows.Forms.RadioButton()
        Me.Feminin = New System.Windows.Forms.RadioButton()
        Me.Supprimer = New System.Windows.Forms.Button()
        Me.Envoyer = New System.Windows.Forms.Button()
        Me.Nationalite = New System.Windows.Forms.ComboBox()
        Me.Cpwd = New System.Windows.Forms.TextBox()
        Me.Pwd = New System.Windows.Forms.TextBox()
        Me.Email = New System.Windows.Forms.TextBox()
        Me.Nom = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Sexe = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Tableau = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.entete = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        CType(Me.Tableau, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Panel1.Controls.Add(Me.Modifier)
        Me.Panel1.Controls.Add(Me.Masculin)
        Me.Panel1.Controls.Add(Me.Feminin)
        Me.Panel1.Controls.Add(Me.Supprimer)
        Me.Panel1.Controls.Add(Me.Envoyer)
        Me.Panel1.Controls.Add(Me.Nationalite)
        Me.Panel1.Controls.Add(Me.Cpwd)
        Me.Panel1.Controls.Add(Me.Pwd)
        Me.Panel1.Controls.Add(Me.Email)
        Me.Panel1.Controls.Add(Me.Nom)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Sexe)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(28, 167)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(730, 710)
        Me.Panel1.TabIndex = 0
        '
        'Modifier
        '
        Me.Modifier.Location = New System.Drawing.Point(282, 631)
        Me.Modifier.Name = "Modifier"
        Me.Modifier.Size = New System.Drawing.Size(132, 52)
        Me.Modifier.TabIndex = 16
        Me.Modifier.Text = "Edit"
        Me.Modifier.UseVisualStyleBackColor = True
        '
        'Masculin
        '
        Me.Masculin.AutoSize = True
        Me.Masculin.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Masculin.Location = New System.Drawing.Point(463, 251)
        Me.Masculin.Name = "Masculin"
        Me.Masculin.Size = New System.Drawing.Size(58, 33)
        Me.Masculin.TabIndex = 15
        Me.Masculin.TabStop = True
        Me.Masculin.Text = "M"
        Me.Masculin.UseVisualStyleBackColor = True
        '
        'Feminin
        '
        Me.Feminin.AutoSize = True
        Me.Feminin.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Feminin.Location = New System.Drawing.Point(319, 251)
        Me.Feminin.Name = "Feminin"
        Me.Feminin.Size = New System.Drawing.Size(53, 33)
        Me.Feminin.TabIndex = 14
        Me.Feminin.TabStop = True
        Me.Feminin.Text = "F"
        Me.Feminin.UseVisualStyleBackColor = True
        '
        'Supprimer
        '
        Me.Supprimer.Location = New System.Drawing.Point(463, 631)
        Me.Supprimer.Name = "Supprimer"
        Me.Supprimer.Size = New System.Drawing.Size(132, 52)
        Me.Supprimer.TabIndex = 13
        Me.Supprimer.Text = "Reset"
        Me.Supprimer.UseVisualStyleBackColor = True
        '
        'Envoyer
        '
        Me.Envoyer.Location = New System.Drawing.Point(106, 631)
        Me.Envoyer.Name = "Envoyer"
        Me.Envoyer.Size = New System.Drawing.Size(132, 52)
        Me.Envoyer.TabIndex = 12
        Me.Envoyer.Text = "Submit"
        Me.Envoyer.UseVisualStyleBackColor = True
        '
        'Nationalite
        '
        Me.Nationalite.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Nationalite.FormattingEnabled = True
        Me.Nationalite.Items.AddRange(New Object() {"Camerouninan", "Nigerian", "Congolese", "Gabonese", "French"})
        Me.Nationalite.Location = New System.Drawing.Point(291, 148)
        Me.Nationalite.Name = "Nationalite"
        Me.Nationalite.Size = New System.Drawing.Size(314, 37)
        Me.Nationalite.TabIndex = 11
        '
        'Cpwd
        '
        Me.Cpwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Cpwd.Location = New System.Drawing.Point(291, 519)
        Me.Cpwd.Name = "Cpwd"
        Me.Cpwd.Size = New System.Drawing.Size(314, 35)
        Me.Cpwd.TabIndex = 10
        Me.Cpwd.UseSystemPasswordChar = True
        '
        'Pwd
        '
        Me.Pwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pwd.Location = New System.Drawing.Point(291, 431)
        Me.Pwd.Name = "Pwd"
        Me.Pwd.Size = New System.Drawing.Size(314, 35)
        Me.Pwd.TabIndex = 9
        Me.Pwd.UseSystemPasswordChar = True
        '
        'Email
        '
        Me.Email.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Email.Location = New System.Drawing.Point(291, 334)
        Me.Email.Name = "Email"
        Me.Email.Size = New System.Drawing.Size(314, 35)
        Me.Email.TabIndex = 8
        '
        'Nom
        '
        Me.Nom.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Nom.Location = New System.Drawing.Point(291, 34)
        Me.Nom.Name = "Nom"
        Me.Nom.Size = New System.Drawing.Size(314, 35)
        Me.Nom.TabIndex = 6
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(60, 522)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(208, 29)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Confirm password"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(60, 434)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(120, 29)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Password"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(60, 337)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(74, 29)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Email"
        '
        'Sexe
        '
        Me.Sexe.AutoSize = True
        Me.Sexe.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Sexe.Location = New System.Drawing.Point(60, 253)
        Me.Sexe.Name = "Sexe"
        Me.Sexe.Size = New System.Drawing.Size(68, 29)
        Me.Sexe.TabIndex = 2
        Me.Sexe.Text = "Sexe"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(60, 151)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(125, 29)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Nationality"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(60, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(88, 29)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Fname"
        '
        'Tableau
        '
        Me.Tableau.BackgroundColor = System.Drawing.SystemColors.ButtonFace
        Me.Tableau.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Tableau.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5})
        Me.Tableau.Location = New System.Drawing.Point(754, 167)
        Me.Tableau.Name = "Tableau"
        Me.Tableau.RowTemplate.Height = 28
        Me.Tableau.Size = New System.Drawing.Size(806, 710)
        Me.Tableau.TabIndex = 1
        '
        'Column1
        '
        Me.Column1.HeaderText = "Fname"
        Me.Column1.Name = "Column1"
        '
        'Column2
        '
        Me.Column2.HeaderText = "Nationality"
        Me.Column2.Name = "Column2"
        '
        'Column3
        '
        Me.Column3.HeaderText = "Sexe"
        Me.Column3.Name = "Column3"
        '
        'Column4
        '
        Me.Column4.HeaderText = "Email"
        Me.Column4.Name = "Column4"
        '
        'Column5
        '
        Me.Column5.HeaderText = "Password"
        Me.Column5.Name = "Column5"
        '
        'entete
        '
        Me.entete.AutoSize = True
        Me.entete.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.entete.Font = New System.Drawing.Font("Mistral", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.entete.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.entete.Location = New System.Drawing.Point(326, 9)
        Me.entete.Name = "entete"
        Me.entete.Size = New System.Drawing.Size(279, 114)
        Me.entete.TabIndex = 2
        Me.entete.Text = "Register"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.entete)
        Me.Panel2.Location = New System.Drawing.Point(310, 21)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(805, 123)
        Me.Panel2.TabIndex = 3
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1715, 843)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Tableau)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.Tableau, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Nationalite As ComboBox
    Friend WithEvents Cpwd As TextBox
    Friend WithEvents Pwd As TextBox
    Friend WithEvents Email As TextBox
    Friend WithEvents Nom As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Sexe As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Masculin As RadioButton
    Friend WithEvents Feminin As RadioButton
    Friend WithEvents Supprimer As Button
    Friend WithEvents Envoyer As Button
    Friend WithEvents Tableau As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Modifier As Button
    Friend WithEvents entete As Label
    Friend WithEvents Panel2 As Panel
End Class
