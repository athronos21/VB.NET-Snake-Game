Public Class Form1

    ' 1=Easy, 2=Medium, 3=Hard
    Public Shared SelectedLevel As Integer = 2
    ' 1=Full Border (walls kill), 2=Block (obstacle bars), 3=Full Open (wrap, no bars)
    Public Shared SelectedType As Integer = 1
    ' High score tracking
    Public Shared HighScore As Integer = 0

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SelectedLevel = 2
        SelectedType  = 1
        UpdateLevelHighlight()
        UpdateTypeHighlight()
        UpdateScoreDisplay()
    End Sub

    Private Sub Form1_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.VisibleChanged
        If Me.Visible Then
            UpdateScoreDisplay()
        End If
    End Sub

    Private Sub UpdateScoreDisplay()
        If HighScore > 0 Then
            lblScore.Text = "High Score: " & HighScore
            lblScore.ForeColor = Color.Gold
        Else
            lblScore.Text = "No high score yet"
            lblScore.ForeColor = Color.Gray
        End If
    End Sub

    ' ── Level selection ──────────────────────────────────────────

    Private Sub lblEasy_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblEasy.Click
        SelectedLevel = 1
        UpdateLevelHighlight()
    End Sub

    Private Sub lblMedium_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblMedium.Click
        SelectedLevel = 2
        UpdateLevelHighlight()
    End Sub

    Private Sub lblHard_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblHard.Click
        SelectedLevel = 3
        UpdateLevelHighlight()
    End Sub

    Private Sub UpdateLevelHighlight()
        lblEasy.Font   = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        lblMedium.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        lblHard.Font   = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Select Case SelectedLevel
            Case 1 : lblEasy.Font   = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline)
            Case 2 : lblMedium.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline)
            Case 3 : lblHard.Font   = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline)
        End Select
    End Sub

    ' ── Type selection ───────────────────────────────────────────

    Private Sub lblBorder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblBorder.Click
        SelectedType = 1
        UpdateTypeHighlight()
    End Sub

    Private Sub lblBlock_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblBlock.Click
        SelectedType = 2
        UpdateTypeHighlight()
    End Sub

    Private Sub lblOpen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblOpen.Click
        SelectedType = 3
        UpdateTypeHighlight()
    End Sub

    Private Sub UpdateTypeHighlight()
        lblBorder.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        lblBlock.Font  = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        lblOpen.Font   = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Select Case SelectedType
            Case 1 : lblBorder.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline)
            Case 2 : lblBlock.Font  = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline)
            Case 3 : lblOpen.Font   = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline)
        End Select
    End Sub

    ' ── Hover effects ────────────────────────────────────────────

    Private Sub lblEasy_MouseEnter(ByVal s As Object, ByVal e As EventArgs) Handles lblEasy.MouseEnter
        lblEasy.ForeColor = Color.White
    End Sub
    Private Sub lblEasy_MouseLeave(ByVal s As Object, ByVal e As EventArgs) Handles lblEasy.MouseLeave
        lblEasy.ForeColor = Color.LightGreen
    End Sub
    Private Sub lblMedium_MouseEnter(ByVal s As Object, ByVal e As EventArgs) Handles lblMedium.MouseEnter
        lblMedium.ForeColor = Color.White
    End Sub
    Private Sub lblMedium_MouseLeave(ByVal s As Object, ByVal e As EventArgs) Handles lblMedium.MouseLeave
        lblMedium.ForeColor = Color.Yellow
    End Sub
    Private Sub lblHard_MouseEnter(ByVal s As Object, ByVal e As EventArgs) Handles lblHard.MouseEnter
        lblHard.ForeColor = Color.White
    End Sub
    Private Sub lblHard_MouseLeave(ByVal s As Object, ByVal e As EventArgs) Handles lblHard.MouseLeave
        lblHard.ForeColor = Color.OrangeRed
    End Sub

    Private Sub lblBorder_MouseEnter(ByVal s As Object, ByVal e As EventArgs) Handles lblBorder.MouseEnter
        lblBorder.ForeColor = Color.White
    End Sub
    Private Sub lblBorder_MouseLeave(ByVal s As Object, ByVal e As EventArgs) Handles lblBorder.MouseLeave
        lblBorder.ForeColor = Color.DeepSkyBlue
    End Sub
    Private Sub lblBlock_MouseEnter(ByVal s As Object, ByVal e As EventArgs) Handles lblBlock.MouseEnter
        lblBlock.ForeColor = Color.White
    End Sub
    Private Sub lblBlock_MouseLeave(ByVal s As Object, ByVal e As EventArgs) Handles lblBlock.MouseLeave
        lblBlock.ForeColor = Color.Violet
    End Sub
    Private Sub lblOpen_MouseEnter(ByVal s As Object, ByVal e As EventArgs) Handles lblOpen.MouseEnter
        lblOpen.ForeColor = Color.White
    End Sub
    Private Sub lblOpen_MouseLeave(ByVal s As Object, ByVal e As EventArgs) Handles lblOpen.MouseLeave
        lblOpen.ForeColor = Color.Aquamarine
    End Sub

    Private Sub lblStart_MouseEnter(ByVal s As Object, ByVal e As EventArgs) Handles lblStart.MouseEnter
        lblStart.ForeColor = Color.LightSkyBlue
    End Sub
    Private Sub lblStart_MouseLeave(ByVal s As Object, ByVal e As EventArgs) Handles lblStart.MouseLeave
        lblStart.ForeColor = Color.Red
    End Sub
    Private Sub lblQuit_MouseEnter(ByVal s As Object, ByVal e As EventArgs) Handles lblQuit.MouseEnter
        lblQuit.ForeColor = Color.LightPink
    End Sub
    Private Sub lblQuit_MouseLeave(ByVal s As Object, ByVal e As EventArgs) Handles lblQuit.MouseLeave
        lblQuit.ForeColor = Color.Wheat
    End Sub

    ' ── Actions ──────────────────────────────────────────────────

    Private Sub lblStart_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblStart.Click
        game.Show()
    End Sub

    Private Sub lblAbout_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblAbout.Click
        Dim aboutForm As New About()
        aboutForm.ShowDialog()
    End Sub

    Private Sub lblAbout_MouseEnter(ByVal s As Object, ByVal e As EventArgs) Handles lblAbout.MouseEnter
        lblAbout.ForeColor = Color.White
    End Sub
    Private Sub lblAbout_MouseLeave(ByVal s As Object, ByVal e As EventArgs) Handles lblAbout.MouseLeave
        lblAbout.ForeColor = Color.MediumPurple
    End Sub

    Private Sub lblQuit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblQuit.Click
        End
    End Sub

End Class
