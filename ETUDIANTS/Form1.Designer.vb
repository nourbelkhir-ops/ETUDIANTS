<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        btnajouter = New Button()
        btnannuler = New Button()
        dgvEtudiants0 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        txtnom = New TextBox()
        txtnote = New TextBox()
        txtprenom = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        ErrorProvider1 = New ErrorProvider(components)
        btnafficher = New Button()
        CType(dgvEtudiants0, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnajouter
        ' 
        btnajouter.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnajouter.Location = New Point(690, 334)
        btnajouter.Name = "btnajouter"
        btnajouter.Size = New Size(111, 54)
        btnajouter.TabIndex = 1
        btnajouter.Text = "Ajouter"
        btnajouter.UseVisualStyleBackColor = True
        ' 
        ' btnannuler
        ' 
        btnannuler.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnannuler.Location = New Point(893, 334)
        btnannuler.Name = "btnannuler"
        btnannuler.Size = New Size(94, 54)
        btnannuler.TabIndex = 2
        btnannuler.Text = "Annuler"
        btnannuler.UseVisualStyleBackColor = True
        ' 
        ' dgvEtudiants0
        ' 
        dgvEtudiants0.AllowUserToOrderColumns = True
        dgvEtudiants0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvEtudiants0.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3})
        dgvEtudiants0.GridColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        dgvEtudiants0.Location = New Point(552, 45)
        dgvEtudiants0.Name = "dgvEtudiants0"
        dgvEtudiants0.RowHeadersWidth = 51
        dgvEtudiants0.Size = New Size(425, 188)
        dgvEtudiants0.TabIndex = 3
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "Nom"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 125
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Prenom"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 125
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Note"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 125
        ' 
        ' txtnom
        ' 
        txtnom.Location = New Point(193, 51)
        txtnom.Name = "txtnom"
        txtnom.Size = New Size(125, 27)
        txtnom.TabIndex = 4
        ' 
        ' txtnote
        ' 
        txtnote.Location = New Point(193, 284)
        txtnote.Name = "txtnote"
        txtnote.Size = New Size(125, 27)
        txtnote.TabIndex = 5
        ' 
        ' txtprenom
        ' 
        txtprenom.Location = New Point(193, 163)
        txtprenom.Name = "txtprenom"
        txtprenom.Size = New Size(125, 27)
        txtprenom.TabIndex = 6
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(71, 125)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 20)
        Label2.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(22, 157)
        Label3.Name = "Label3"
        Label3.Size = New Size(97, 31)
        Label3.TabIndex = 8
        Label3.Text = "prenom"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(32, 280)
        Label4.Name = "Label4"
        Label4.Size = New Size(62, 31)
        Label4.TabIndex = 9
        Label4.Text = "note"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(32, 45)
        Label5.Name = "Label5"
        Label5.Size = New Size(62, 31)
        Label5.TabIndex = 10
        Label5.Text = "nom"
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' btnafficher
        ' 
        btnafficher.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnafficher.Location = New Point(472, 334)
        btnafficher.Name = "btnafficher"
        btnafficher.Size = New Size(127, 54)
        btnafficher.TabIndex = 11
        btnafficher.Text = "Afficher"
        btnafficher.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        ClientSize = New Size(1082, 450)
        Controls.Add(btnafficher)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtprenom)
        Controls.Add(txtnote)
        Controls.Add(txtnom)
        Controls.Add(dgvEtudiants0)
        Controls.Add(btnannuler)
        Controls.Add(btnajouter)
        Name = "Form1"
        Text = "Form1"
        CType(dgvEtudiants0, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents btnajouter As Button
    Friend WithEvents btnannuler As Button
    Friend WithEvents dgvEtudiants0 As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents txtnom As TextBox
    Friend WithEvents txtnote As TextBox
    Friend WithEvents txtprenom As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents btnafficher As Button

End Class
