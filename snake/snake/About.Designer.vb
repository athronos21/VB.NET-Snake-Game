<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class About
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
        Me.grpTitle   = New System.Windows.Forms.GroupBox
        Me.lblGame    = New System.Windows.Forms.Label
        Me.grpGroup   = New System.Windows.Forms.GroupBox
        Me.lblGrpHead = New System.Windows.Forms.Label
        Me.lblM1      = New System.Windows.Forms.Label
        Me.lblM2      = New System.Windows.Forms.Label
        Me.lblM3      = New System.Windows.Forms.Label
        Me.lblM4      = New System.Windows.Forms.Label
        Me.lblM5      = New System.Windows.Forms.Label
        Me.grpClose   = New System.Windows.Forms.GroupBox
        Me.lblClose   = New System.Windows.Forms.Label
        Me.grpTitle.SuspendLayout()
        Me.grpGroup.SuspendLayout()
        Me.grpClose.SuspendLayout()
        Me.SuspendLayout()

        ' ── grpTitle ─────────────────────────────────────────────
        Me.grpTitle.Font      = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.grpTitle.ForeColor = System.Drawing.Color.Silver
        Me.grpTitle.Location  = New System.Drawing.Point(10, 10)
        Me.grpTitle.Name      = "grpTitle"
        Me.grpTitle.Size      = New System.Drawing.Size(300, 55)
        Me.grpTitle.TabIndex  = 0
        Me.grpTitle.TabStop   = False
        Me.grpTitle.Text      = ""

        Me.lblGame.AutoSize  = True
        Me.lblGame.Font      = New System.Drawing.Font("Ravie", 16.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGame.ForeColor = System.Drawing.Color.Lime
        Me.lblGame.Location  = New System.Drawing.Point(45, 15)
        Me.lblGame.Name      = "lblGame"
        Me.lblGame.TabIndex  = 0
        Me.lblGame.Text      = "SNAKE GAME"

        Me.grpTitle.Controls.Add(Me.lblGame)

        ' ── grpGroup ─────────────────────────────────────────────
        Me.grpGroup.Font      = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.grpGroup.ForeColor = System.Drawing.Color.Silver
        Me.grpGroup.Location  = New System.Drawing.Point(10, 75)
        Me.grpGroup.Name      = "grpGroup"
        Me.grpGroup.Size      = New System.Drawing.Size(300, 195)
        Me.grpGroup.TabIndex  = 1
        Me.grpGroup.TabStop   = False
        Me.grpGroup.Text      = " Group 2 "

        ' Group heading
        Me.lblGrpHead.AutoSize  = True
        Me.lblGrpHead.Font      = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline)
        Me.lblGrpHead.ForeColor = System.Drawing.Color.Gold
        Me.lblGrpHead.Location  = New System.Drawing.Point(15, 18)
        Me.lblGrpHead.Name      = "lblGrpHead"
        Me.lblGrpHead.TabIndex  = 0
        Me.lblGrpHead.Text      = "NAME                        ID"

        ' Member 1
        Me.lblM1.AutoSize  = True
        Me.lblM1.Font      = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular)
        Me.lblM1.ForeColor = System.Drawing.Color.White
        Me.lblM1.Location  = New System.Drawing.Point(15, 45)
        Me.lblM1.Name      = "lblM1"
        Me.lblM1.TabIndex  = 1
        Me.lblM1.Text      = "Atronos Sisay              0761/16"

        ' Member 2
        Me.lblM2.AutoSize  = True
        Me.lblM2.Font      = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular)
        Me.lblM2.ForeColor = System.Drawing.Color.White
        Me.lblM2.Location  = New System.Drawing.Point(15, 75)
        Me.lblM2.Name      = "lblM2"
        Me.lblM2.TabIndex  = 2
        Me.lblM2.Text      = "Beka Girma                 0821/16"

        ' Member 3
        Me.lblM3.AutoSize  = True
        Me.lblM3.Font      = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular)
        Me.lblM3.ForeColor = System.Drawing.Color.White
        Me.lblM3.Location  = New System.Drawing.Point(15, 105)
        Me.lblM3.Name      = "lblM3"
        Me.lblM3.TabIndex  = 3
        Me.lblM3.Text      = "Eleni Zenebe               1115/16"

        ' Member 4
        Me.lblM4.AutoSize  = True
        Me.lblM4.Font      = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular)
        Me.lblM4.ForeColor = System.Drawing.Color.White
        Me.lblM4.Location  = New System.Drawing.Point(15, 135)
        Me.lblM4.Name      = "lblM4"
        Me.lblM4.TabIndex  = 4
        Me.lblM4.Text      = "Abu Kaba                   0558/16"

        ' Member 5
        Me.lblM5.AutoSize  = True
        Me.lblM5.Font      = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular)
        Me.lblM5.ForeColor = System.Drawing.Color.White
        Me.lblM5.Location  = New System.Drawing.Point(15, 165)
        Me.lblM5.Name      = "lblM5"
        Me.lblM5.TabIndex  = 5
        Me.lblM5.Text      = "Muhajir Bashir             2077/16"

        Me.grpGroup.Controls.Add(Me.lblGrpHead)
        Me.grpGroup.Controls.Add(Me.lblM1)
        Me.grpGroup.Controls.Add(Me.lblM2)
        Me.grpGroup.Controls.Add(Me.lblM3)
        Me.grpGroup.Controls.Add(Me.lblM4)
        Me.grpGroup.Controls.Add(Me.lblM5)

        ' ── grpClose ─────────────────────────────────────────────
        Me.grpClose.Font      = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.grpClose.ForeColor = System.Drawing.Color.Silver
        Me.grpClose.Location  = New System.Drawing.Point(10, 280)
        Me.grpClose.Name      = "grpClose"
        Me.grpClose.Size      = New System.Drawing.Size(300, 45)
        Me.grpClose.TabIndex  = 2
        Me.grpClose.TabStop   = False
        Me.grpClose.Text      = ""

        Me.lblClose.AutoSize  = True
        Me.lblClose.Font      = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblClose.ForeColor = System.Drawing.Color.OrangeRed
        Me.lblClose.Location  = New System.Drawing.Point(110, 13)
        Me.lblClose.Name      = "lblClose"
        Me.lblClose.TabIndex  = 0
        Me.lblClose.Text      = "✖  Close"
        Me.lblClose.Cursor    = Cursors.Hand

        Me.grpClose.Controls.Add(Me.lblClose)

        ' ── Form ─────────────────────────────────────────────────
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor           = System.Drawing.Color.Black
        Me.ClientSize          = New System.Drawing.Size(320, 338)
        Me.Controls.Add(Me.grpTitle)
        Me.Controls.Add(Me.grpGroup)
        Me.Controls.Add(Me.grpClose)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name            = "About"
        Me.ShowIcon        = False
        Me.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text            = "About"
        Me.grpTitle.ResumeLayout(False)
        Me.grpTitle.PerformLayout()
        Me.grpGroup.ResumeLayout(False)
        Me.grpGroup.PerformLayout()
        Me.grpClose.ResumeLayout(False)
        Me.grpClose.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpTitle   As System.Windows.Forms.GroupBox
    Friend WithEvents lblGame    As System.Windows.Forms.Label
    Friend WithEvents grpGroup   As System.Windows.Forms.GroupBox
    Friend WithEvents lblGrpHead As System.Windows.Forms.Label
    Friend WithEvents lblM1      As System.Windows.Forms.Label
    Friend WithEvents lblM2      As System.Windows.Forms.Label
    Friend WithEvents lblM3      As System.Windows.Forms.Label
    Friend WithEvents lblM4      As System.Windows.Forms.Label
    Friend WithEvents lblM5      As System.Windows.Forms.Label
    Friend WithEvents grpClose   As System.Windows.Forms.GroupBox
    Friend WithEvents lblClose   As System.Windows.Forms.Label

End Class
