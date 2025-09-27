Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar
Imports System.Drawing.Drawing2D

Public Class Inicio

    Dim containerPanel As Panel
    Public Sub New()
        'Conecta_banco()
        InitializeComponent()

        containerPanel = Panel1
    End Sub

    Private Function CreateRoundRectangle(rect As Rectangle, radius As Integer) As Drawing2D.GraphicsPath
        Dim path As New Drawing2D.GraphicsPath()
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Private Sub Inicio_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CentralizarPanel()
        btn_padrao.Cursor = Cursors.Hand
        btn_preferencial.Cursor = Cursors.Hand
        PictureBox1.Cursor = Cursors.Hand
    End Sub

    Private Sub inicio_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        CentralizarPanel()
    End Sub

    Private Sub CentralizarPanel()
        Panel1.Left = (Me.ClientSize.Width - Panel1.Width) \ 2
        Panel1.Top = (Me.ClientSize.Height - Panel1.Height) \ 2
    End Sub

    Private Sub btn_pradrao_Click(sender As Object, e As EventArgs) Handles btn_padrao.Click
        Criar_chamada("N")
    End Sub

    Private Sub btn_preferencial_Click(sender As Object, e As EventArgs) Handles btn_preferencial.Click
        Criar_chamada("P")
    End Sub
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Inicio_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Comeco.Show()
        Me.Hide()
    End Sub
End Class
