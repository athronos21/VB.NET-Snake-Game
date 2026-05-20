Public Class GameOver

    ' Result: True = Restart, False = Exit
    Public Restart As Boolean = False

    Public Sub SetScores(ByVal currentScore As Integer, ByVal highScore As Integer)
        lblScore.Text = "Score:       " & currentScore
        lblHigh.Text  = "High Score:  " & highScore

        If currentScore >= highScore AndAlso currentScore > 0 Then
            lblNew.Visible    = True
            lblHigh.ForeColor = System.Drawing.Color.Gold
            grpMain.Size      = New System.Drawing.Size(260, 130)
            Me.ClientSize     = New System.Drawing.Size(280, 210)
        Else
            lblNew.Visible = False
            grpMain.Size   = New System.Drawing.Size(260, 105)
            Me.ClientSize  = New System.Drawing.Size(280, 185)
            grpButtons.Location = New System.Drawing.Point(10, 125)
        End If
    End Sub

    ' ── Hover effects ────────────────────────────────────────────

    Private Sub lblRestart_MouseEnter(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblRestart.MouseEnter
        lblRestart.ForeColor = System.Drawing.Color.White
    End Sub
    Private Sub lblRestart_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblRestart.MouseLeave
        lblRestart.ForeColor = System.Drawing.Color.LightSkyBlue
    End Sub

    Private Sub lblExit_MouseEnter(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblExit.MouseEnter
        lblExit.ForeColor = System.Drawing.Color.White
    End Sub
    Private Sub lblExit_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblExit.MouseLeave
        lblExit.ForeColor = System.Drawing.Color.OrangeRed
    End Sub

    ' ── Actions ──────────────────────────────────────────────────

    Private Sub lblRestart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblRestart.Click
        Restart = True
        Me.Close()
    End Sub

    Private Sub lblExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblExit.Click
        Restart = False
        Me.Close()
    End Sub

End Class
