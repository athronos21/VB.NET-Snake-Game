<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GameOver
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.grpMain    = New System.Windows.Forms.GroupBox
        Me.lblTitle   = New System.Windows.Forms.Label
        Me.lblScore   = New System.Windows.Forms.Label
        Me.lblHigh    = New System.Windows.Forms.Label
        Me.lblNew     = New System.Windows.Forms.Label
        Me.grpButtons = New System.Windows.Forms.GroupBox
        Me.lblRestart = New System.Windows.Forms.Label
        Me.lblExit    = New System.Windows.Forms.Label
        Me.grpMain.SuspendLayout()
        Me.grpButtons.SuspendLayout()
        Me.SuspendLayout()

        ' ── grpMain ──────────────────────────────────────────────
        Me.grpMain.Font      = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.grpMain.ForeColor = System.Drawing.Color.Silver
        Me.grpMain.Location  = New System.Drawing.Point(10, 10)
        Me.grpMain.Name      = "grpMain"
        Me.grpMain.Size      = New System.Drawing.Size(260, 130)
        Me.grpMain.TabIndex  = 0
        Me.grpMain.TabStop   = False
        Me.grpMain.Text      = ""

        ' lblTitle
        Me.lblTitle.AutoSize  = True
        Me.lblTitle.Font      = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.Red
        Me.lblTitle.Location  = New System.Drawing.Point(50, 15)
        Me.lblTitle.Name      = "lblTitle"
        Me.lblTitle.TabIndex  = 0
        Me.lblTitle.Text      = "GAME OVER"

        ' lblScore
        Me.lblScore.AutoSize  = True
        Me.lblScore.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblScore.ForeColor = System.Drawing.Color.White
        Me.lblScore.Location  = New System.Drawing.Point(20, 55)
        Me.lblScore.Name      = "lblScore"
        Me.lblScore.TabIndex  = 1
        Me.lblScore.Text      = "Score:       0"

        ' lblHigh
        Me.lblHigh.AutoSize  = True
        Me.lblHigh.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblHigh.ForeColor = System.Drawing.Color.Gold
        Me.lblHigh.Location  = New System.Drawing.Point(20, 80)
        Me.lblHigh.Name      = "lblHigh"
        Me.lblHigh.TabIndex  = 2
        Me.lblHigh.Text      = "High Score:  0"

        ' lblNew
        Me.lblNew.AutoSize  = True
        Me.lblNew.Font      = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic)
        Me.lblNew.ForeColor = System.Drawing.Color.LightGreen
        Me.lblNew.Location  = New System.Drawing.Point(20, 105)
        Me.lblNew.Name      = "lblNew"
        Me.lblNew.TabIndex  = 3
        Me.lblNew.Text      = "★  New High Score!"
        Me.lblNew.Visible   = False

        Me.grpMain.Controls.Add(Me.lblTitle)
        Me.grpMain.Controls.Add(Me.lblScore)
        Me.grpMain.Controls.Add(Me.lblHigh)
        Me.grpMain.Controls.Add(Me.lblNew)

        ' ── grpButtons ───────────────────────────────────────────
        Me.grpButtons.Font      = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.grpButtons.ForeColor = System.Drawing.Color.Silver
        Me.grpButtons.Location  = New System.Drawing.Point(10, 150)
        Me.grpButtons.Name      = "grpButtons"
        Me.grpButtons.Size      = New System.Drawing.Size(260, 48)
        Me.grpButtons.TabIndex  = 1
        Me.grpButtons.TabStop   = False
        Me.grpButtons.Text      = ""

        ' lblRestart
        Me.lblRestart.AutoSize  = True
        Me.lblRestart.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblRestart.ForeColor = System.Drawing.Color.LightSkyBlue
        Me.lblRestart.Location  = New System.Drawing.Point(20, 14)
        Me.lblRestart.Name      = "lblRestart"
        Me.lblRestart.TabIndex  = 0
        Me.lblRestart.Text      = "▶  Restart"
        Me.lblRestart.Cursor    = Cursors.Hand

        ' lblExit
        Me.lblExit.AutoSize  = True
        Me.lblExit.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblExit.ForeColor = System.Drawing.Color.OrangeRed
        Me.lblExit.Location  = New System.Drawing.Point(160, 14)
        Me.lblExit.Name      = "lblExit"
        Me.lblExit.TabIndex  = 1
        Me.lblExit.Text      = "✖  Exit"
        Me.lblExit.Cursor    = Cursors.Hand

        Me.grpButtons.Controls.Add(Me.lblRestart)
        Me.grpButtons.Controls.Add(Me.lblExit)

        ' ── Form ─────────────────────────────────────────────────
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor           = System.Drawing.Color.Black
        Me.ClientSize          = New System.Drawing.Size(280, 210)
        Me.Controls.Add(Me.grpMain)
        Me.Controls.Add(Me.grpButtons)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name            = "GameOver"
        Me.ShowIcon        = False
        Me.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text            = "Game Over"
        Me.grpMain.ResumeLayout(False)
        Me.grpMain.PerformLayout()
        Me.grpButtons.ResumeLayout(False)
        Me.grpButtons.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpMain    As System.Windows.Forms.GroupBox
    Friend WithEvents lblTitle   As System.Windows.Forms.Label
    Friend WithEvents lblScore   As System.Windows.Forms.Label
    Friend WithEvents lblHigh    As System.Windows.Forms.Label
    Friend WithEvents lblNew     As System.Windows.Forms.Label
    Friend WithEvents grpButtons As System.Windows.Forms.GroupBox
    Friend WithEvents lblRestart As System.Windows.Forms.Label
    Friend WithEvents lblExit    As System.Windows.Forms.Label

End Class
