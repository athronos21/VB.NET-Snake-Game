Public Class About

    Private Sub lblClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblClose.Click
        Me.Close()
    End Sub

    Private Sub lblClose_MouseEnter(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblClose.MouseEnter
        lblClose.ForeColor = System.Drawing.Color.White
    End Sub

    Private Sub lblClose_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblClose.MouseLeave
        lblClose.ForeColor = System.Drawing.Color.OrangeRed
    End Sub

End Class
