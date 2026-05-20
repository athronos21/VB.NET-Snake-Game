<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.lblTitle  = New System.Windows.Forms.Label
        Me.grpStart  = New System.Windows.Forms.GroupBox
        Me.lblStart  = New System.Windows.Forms.Label
        Me.grpLevel  = New System.Windows.Forms.GroupBox
        Me.lblEasy   = New System.Windows.Forms.Label
        Me.lblMedium = New System.Windows.Forms.Label
        Me.lblHard   = New System.Windows.Forms.Label
        Me.grpType   = New System.Windows.Forms.GroupBox
        Me.lblBorder = New System.Windows.Forms.Label
        Me.lblBlock  = New System.Windows.Forms.Label
        Me.lblOpen   = New System.Windows.Forms.Label
        Me.grpQuit   = New System.Windows.Forms.GroupBox
        Me.lblQuit   = New System.Windows.Forms.Label
        Me.grpAbout  = New System.Windows.Forms.GroupBox
        Me.lblAbout  = New System.Windows.Forms.Label
        Me.grpScore  = New System.Windows.Forms.GroupBox
        Me.lblScore  = New System.Windows.Forms.Label
        Me.grpStart.SuspendLayout()
        Me.grpLevel.SuspendLayout()
        Me.grpType.SuspendLayout()
        Me.grpQuit.SuspendLayout()
        Me.grpAbout.SuspendLayout()
        Me.grpScore.SuspendLayout()
        Me.SuspendLayout()

        ' ── Title ────────────────────────────────────────────────
        Me.lblTitle.AutoSize  = True
        Me.lblTitle.Font      = New System.Drawing.Font("Ravie", 24.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.Lime
        Me.lblTitle.Location  = New System.Drawing.Point(55, 15)
        Me.lblTitle.Name      = "lblTitle"
        Me.lblTitle.TabIndex  = 0
        Me.lblTitle.Text      = "SNAKE GAME"

        ' ── GroupBox: Start ──────────────────────────────────────
        Me.grpStart.Font      = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.grpStart.ForeColor = System.Drawing.Color.Silver
        Me.grpStart.Location  = New System.Drawing.Point(15, 70)
        Me.grpStart.Name      = "grpStart"
        Me.grpStart.Size      = New System.Drawing.Size(370, 50)
        Me.grpStart.TabIndex  = 1
        Me.grpStart.TabStop   = False
        Me.grpStart.Text      = ""

        Me.lblStart.AutoSize  = True
        Me.lblStart.Font      = New System.Drawing.Font("Ravie", 14.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStart.ForeColor = System.Drawing.Color.Red
        Me.lblStart.Location  = New System.Drawing.Point(85, 15)
        Me.lblStart.Name      = "lblStart"
        Me.lblStart.TabIndex  = 0
        Me.lblStart.Text      = "▶  Start Game"
        Me.lblStart.Cursor    = Cursors.Hand
        Me.grpStart.Controls.Add(Me.lblStart)

        ' ── GroupBox: Level ──────────────────────────────────────
        Me.grpLevel.Font      = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.grpLevel.ForeColor = System.Drawing.Color.Silver
        Me.grpLevel.Location  = New System.Drawing.Point(15, 130)
        Me.grpLevel.Name      = "grpLevel"
        Me.grpLevel.Size      = New System.Drawing.Size(370, 55)
        Me.grpLevel.TabIndex  = 2
        Me.grpLevel.TabStop   = False
        Me.grpLevel.Text      = " Select Level "

        Me.lblEasy.AutoSize  = True
        Me.lblEasy.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblEasy.ForeColor = System.Drawing.Color.LightGreen
        Me.lblEasy.Location  = New System.Drawing.Point(20, 22)
        Me.lblEasy.Name      = "lblEasy"
        Me.lblEasy.TabIndex  = 0
        Me.lblEasy.Text      = "[ Easy ]"
        Me.lblEasy.Cursor    = Cursors.Hand

        Me.lblMedium.AutoSize  = True
        Me.lblMedium.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblMedium.ForeColor = System.Drawing.Color.Yellow
        Me.lblMedium.Location  = New System.Drawing.Point(120, 22)
        Me.lblMedium.Name      = "lblMedium"
        Me.lblMedium.TabIndex  = 1
        Me.lblMedium.Text      = "[ Medium ]"
        Me.lblMedium.Cursor    = Cursors.Hand

        Me.lblHard.AutoSize  = True
        Me.lblHard.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblHard.ForeColor = System.Drawing.Color.OrangeRed
        Me.lblHard.Location  = New System.Drawing.Point(250, 22)
        Me.lblHard.Name      = "lblHard"
        Me.lblHard.TabIndex  = 2
        Me.lblHard.Text      = "[ Hard ]"
        Me.lblHard.Cursor    = Cursors.Hand

        Me.grpLevel.Controls.Add(Me.lblEasy)
        Me.grpLevel.Controls.Add(Me.lblMedium)
        Me.grpLevel.Controls.Add(Me.lblHard)

        ' ── GroupBox: Game Type ───────────────────────────────────
        Me.grpType.Font      = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.grpType.ForeColor = System.Drawing.Color.Silver
        Me.grpType.Location  = New System.Drawing.Point(15, 195)
        Me.grpType.Name      = "grpType"
        Me.grpType.Size      = New System.Drawing.Size(370, 55)
        Me.grpType.TabIndex  = 3
        Me.grpType.TabStop   = False
        Me.grpType.Text      = " Game Type "

        Me.lblBorder.AutoSize  = True
        Me.lblBorder.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblBorder.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.lblBorder.Location  = New System.Drawing.Point(8, 22)
        Me.lblBorder.Name      = "lblBorder"
        Me.lblBorder.TabIndex  = 0
        Me.lblBorder.Text      = "[ Full Border ]"
        Me.lblBorder.Cursor    = Cursors.Hand

        Me.lblBlock.AutoSize  = True
        Me.lblBlock.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblBlock.ForeColor = System.Drawing.Color.Violet
        Me.lblBlock.Location  = New System.Drawing.Point(155, 22)
        Me.lblBlock.Name      = "lblBlock"
        Me.lblBlock.TabIndex  = 1
        Me.lblBlock.Text      = "[ Block ]"
        Me.lblBlock.Cursor    = Cursors.Hand

        Me.lblOpen.AutoSize  = True
        Me.lblOpen.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblOpen.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblOpen.Location  = New System.Drawing.Point(248, 22)
        Me.lblOpen.Name      = "lblOpen"
        Me.lblOpen.TabIndex  = 2
        Me.lblOpen.Text      = "[ Full Open ]"
        Me.lblOpen.Cursor    = Cursors.Hand

        Me.grpType.Controls.Add(Me.lblBorder)
        Me.grpType.Controls.Add(Me.lblBlock)
        Me.grpType.Controls.Add(Me.lblOpen)

        ' ── GroupBox: Quit ───────────────────────────────────────
        Me.grpQuit.Font      = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.grpQuit.ForeColor = System.Drawing.Color.Silver
        Me.grpQuit.Location  = New System.Drawing.Point(15, 260)
        Me.grpQuit.Name      = "grpQuit"
        Me.grpQuit.Size      = New System.Drawing.Size(370, 45)
        Me.grpQuit.TabIndex  = 4
        Me.grpQuit.TabStop   = False
        Me.grpQuit.Text      = ""

        Me.lblQuit.AutoSize  = True
        Me.lblQuit.Font      = New System.Drawing.Font("Ravie", 11.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblQuit.ForeColor = System.Drawing.Color.Wheat
        Me.lblQuit.Location  = New System.Drawing.Point(145, 13)
        Me.lblQuit.Name      = "lblQuit"
        Me.lblQuit.TabIndex  = 0
        Me.lblQuit.Text      = "Quit"
        Me.lblQuit.Cursor    = Cursors.Hand
        Me.grpQuit.Controls.Add(Me.lblQuit)

        ' ── GroupBox: About ──────────────────────────────────────
        Me.grpAbout.Font      = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.grpAbout.ForeColor = System.Drawing.Color.Silver
        Me.grpAbout.Location  = New System.Drawing.Point(15, 315)
        Me.grpAbout.Name      = "grpAbout"
        Me.grpAbout.Size      = New System.Drawing.Size(370, 45)
        Me.grpAbout.TabIndex  = 5
        Me.grpAbout.TabStop   = False
        Me.grpAbout.Text      = ""

        Me.lblAbout.AutoSize  = True
        Me.lblAbout.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblAbout.ForeColor = System.Drawing.Color.MediumPurple
        Me.lblAbout.Location  = New System.Drawing.Point(140, 13)
        Me.lblAbout.Name      = "lblAbout"
        Me.lblAbout.TabIndex  = 0
        Me.lblAbout.Text      = "i  About"
        Me.lblAbout.Cursor    = Cursors.Hand
        Me.grpAbout.Controls.Add(Me.lblAbout)

        ' ── GroupBox: Score ──────────────────────────────────────
        Me.grpScore.Font      = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.grpScore.ForeColor = System.Drawing.Color.Silver
        Me.grpScore.Location  = New System.Drawing.Point(15, 370)
        Me.grpScore.Name      = "grpScore"
        Me.grpScore.Size      = New System.Drawing.Size(370, 45)
        Me.grpScore.TabIndex  = 6
        Me.grpScore.TabStop   = False
        Me.grpScore.Text      = " High Score "

        Me.lblScore.AutoSize  = True
        Me.lblScore.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblScore.ForeColor = System.Drawing.Color.Gray
        Me.lblScore.Location  = New System.Drawing.Point(85, 15)
        Me.lblScore.Name      = "lblScore"
        Me.lblScore.TabIndex  = 0
        Me.lblScore.Text      = "No high score yet"
        Me.grpScore.Controls.Add(Me.lblScore)

        ' ── Form ─────────────────────────────────────────────────
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor           = System.Drawing.Color.Black
        Me.ClientSize          = New System.Drawing.Size(400, 430)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.grpStart)
        Me.Controls.Add(Me.grpLevel)
        Me.Controls.Add(Me.grpType)
        Me.Controls.Add(Me.grpQuit)
        Me.Controls.Add(Me.grpAbout)
        Me.Controls.Add(Me.grpScore)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name            = "Form1"
        Me.ShowIcon        = False
        Me.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text            = "Snake Game"
        Me.grpStart.ResumeLayout(False)
        Me.grpStart.PerformLayout()
        Me.grpLevel.ResumeLayout(False)
        Me.grpLevel.PerformLayout()
        Me.grpType.ResumeLayout(False)
        Me.grpType.PerformLayout()
        Me.grpQuit.ResumeLayout(False)
        Me.grpQuit.PerformLayout()
        Me.grpAbout.ResumeLayout(False)
        Me.grpAbout.PerformLayout()
        Me.grpScore.ResumeLayout(False)
        Me.grpScore.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle  As System.Windows.Forms.Label
    Friend WithEvents grpStart  As System.Windows.Forms.GroupBox
    Friend WithEvents lblStart  As System.Windows.Forms.Label
    Friend WithEvents grpLevel  As System.Windows.Forms.GroupBox
    Friend WithEvents lblEasy   As System.Windows.Forms.Label
    Friend WithEvents lblMedium As System.Windows.Forms.Label
    Friend WithEvents lblHard   As System.Windows.Forms.Label
    Friend WithEvents grpType   As System.Windows.Forms.GroupBox
    Friend WithEvents lblBorder As System.Windows.Forms.Label
    Friend WithEvents lblBlock  As System.Windows.Forms.Label
    Friend WithEvents lblOpen   As System.Windows.Forms.Label
    Friend WithEvents grpQuit   As System.Windows.Forms.GroupBox
    Friend WithEvents lblQuit   As System.Windows.Forms.Label
    Friend WithEvents grpAbout  As System.Windows.Forms.GroupBox
    Friend WithEvents lblAbout  As System.Windows.Forms.Label
    Friend WithEvents grpScore  As System.Windows.Forms.GroupBox
    Friend WithEvents lblScore  As System.Windows.Forms.Label

End Class
