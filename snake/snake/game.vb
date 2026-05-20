Public Class game

    ' ── Direction ────────────────────────────────────────────────
    Public kup        As Boolean
    Public kdown      As Boolean
    Public kleft      As Boolean
    Public kright     As Boolean
    Public key_pressed As Boolean

    ' ── Snake body: snakeX(0)/snakeY(0) = head, length = snakeLen ─
    Public Const MAX_LEN As Integer = 45
    Public snakeX(MAX_LEN) As Integer
    Public snakeY(MAX_LEN) As Integer
    Public snakeLen       As Integer   ' current number of segments

    ' ── Food ─────────────────────────────────────────────────────
    Public foodX As Integer
    Public foodY As Integer

    ' ── Obstacle bars ────────────────────────────────────────────
    Public bar_x(29) As Integer
    Public bar_y(29) As Integer

    ' ── State ────────────────────────────────────────────────────
    Public score    As Integer
    Public level    As Integer
    Public gameType As Integer  ' 1=Full Border, 2=Block, 3=Full Open

    ' ── Label controls array (body segments, index 0 = head) ─────
    ' We reuse the existing named labels via a helper array built at load
    Private bodyLabels() As System.Windows.Forms.Label

    ' ── Border wall panel (Full Border type only) ────────────────
    Private wallVisible As Boolean = False

    ' ────────────────────────────────────────────────────────────
    '  INITIALISE
    ' ────────────────────────────────────────────────────────────

    Private Sub game_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Form1.Hide()
        BuildBodyLabelArray()
        set_bar_positions()
        ApplySettings()
        ResetGame()
        Timer1.Start()
    End Sub

    ' Map the 46 named Label controls into an array so we can loop over them
    Private Sub BuildBodyLabelArray()
        ReDim bodyLabels(MAX_LEN)
        bodyLabels(0)  = maincar
        bodyLabels(1)  = car0
        bodyLabels(2)  = car1
        bodyLabels(3)  = car2
        bodyLabels(4)  = car3
        bodyLabels(5)  = car4
        bodyLabels(6)  = car5
        bodyLabels(7)  = car6
        bodyLabels(8)  = car7
        bodyLabels(9)  = car8
        bodyLabels(10) = car9
        bodyLabels(11) = car10
        bodyLabels(12) = car11
        bodyLabels(13) = car12
        bodyLabels(14) = car13
        bodyLabels(15) = car14
        bodyLabels(16) = car15
        bodyLabels(17) = car16
        bodyLabels(18) = car17
        bodyLabels(19) = car18
        bodyLabels(20) = car19
        bodyLabels(21) = car20
        bodyLabels(22) = car21
        bodyLabels(23) = car22
        bodyLabels(24) = car23
        bodyLabels(25) = car24
        bodyLabels(26) = car25
        bodyLabels(27) = car26
        bodyLabels(28) = car27
        bodyLabels(29) = car28
        bodyLabels(30) = car29
        bodyLabels(31) = car30
        bodyLabels(32) = car31
        bodyLabels(33) = car32
        bodyLabels(34) = car33
        bodyLabels(35) = car34
        bodyLabels(36) = car35
        bodyLabels(37) = car36
        bodyLabels(38) = car37
        bodyLabels(39) = car38
        bodyLabels(40) = car39
        bodyLabels(41) = car40
        bodyLabels(42) = car41
        bodyLabels(43) = car42
        bodyLabels(44) = car43
        bodyLabels(45) = car44
    End Sub

    ' Full game reset — called on load and on restart
    Private Sub ResetGame()
        ' Direction: start moving left
        kup         = False
        kdown       = False
        kleft       = True
        kright      = False
        key_pressed = False

        ' Snake starts with 3 segments — inside playable area for all types
        ' For Full Border (gameType=1) the wall occupies x=0,19 and y=0,19,
        ' so the playable interior is 1..18.  Use the same safe start for all types.
        snakeLen    = 3
        snakeX(0)   = 12 : snakeY(0) = 10   ' head
        snakeX(1)   = 13 : snakeY(1) = 10
        snakeX(2)   = 14 : snakeY(2) = 10

        score = 0

        ' Hide all body labels, then show the starting 3
        HideAllBodyLabels()
        For i As Integer = 0 To snakeLen - 1
            bodyLabels(i).Visible = True
        Next

        ' Place head image
        bodyLabels(0).Image = My.Resources.left

        ' Draw initial positions
        RenderSnake()

        ' Spawn first food
        SpawnFood()
        UpdateTitle()
    End Sub

    ' ────────────────────────────────────────────────────────────
    '  GAME LOOP
    ' ────────────────────────────────────────────────────────────

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        ' 1. Shift body: each segment takes the position of the one ahead
        For i As Integer = snakeLen - 1 To 1 Step -1
            snakeX(i) = snakeX(i - 1)
            snakeY(i) = snakeY(i - 1)
        Next

        ' 2. Move head in current direction
        If kup Then
            snakeY(0) += 1
            bodyLabels(0).Image = My.Resources.up
        ElseIf kdown Then
            snakeY(0) -= 1
            bodyLabels(0).Image = My.Resources.down
        ElseIf kleft Then
            snakeX(0) -= 1
            bodyLabels(0).Image = My.Resources.left
        ElseIf kright Then
            snakeX(0) += 1
            bodyLabels(0).Image = My.Resources.right
        End If
        key_pressed = False

        ' 3. Border handling (wrap or die)
        If HandleBorder() Then
            GameOver()
            Return
        End If

        ' 4. Collision checks
        If CheckBarCollision() OrElse CheckSelfCollision() Then
            GameOver()
            Return
        End If

        ' 5. Render
        RenderSnake()

        ' 6. Food eaten?
        If snakeX(0) = foodX AndAlso snakeY(0) = foodY Then
            EatFood()
        End If

        UpdateTitle()
    End Sub

    ' ────────────────────────────────────────────────────────────
    '  BORDER
    ' ────────────────────────────────────────────────────────────

    ' Returns True if the snake should die (hit a wall)
    Private Function HandleBorder() As Boolean
        Select Case gameType
            Case 1  ' Full Border — wall occupies the outer ring (x=0,19 and y=0,19)
                    ' Die when the snake steps onto or outside the wall cells
                If snakeX(0) <= 0 OrElse snakeX(0) >= 19 OrElse _
                   snakeY(0) <= 0 OrElse snakeY(0) >= 19 Then
                    Return True
                End If
            Case 2, 3  ' Block / Full Open — wrap around
                If snakeX(0) < 0  Then snakeX(0) = 19
                If snakeX(0) > 19 Then snakeX(0) = 0
                If snakeY(0) < 0  Then snakeY(0) = 19
                If snakeY(0) > 19 Then snakeY(0) = 0
        End Select
        Return False
    End Function

    ' ────────────────────────────────────────────────────────────
    '  COLLISION
    ' ────────────────────────────────────────────────────────────

    ' True if head hits an obstacle bar (Block type only)
    Private Function CheckBarCollision() As Boolean
        If gameType <> 2 Then Return False
        For i As Integer = 0 To 29
            If snakeX(0) = bar_x(i) AndAlso snakeY(0) = bar_y(i) Then
                Return True
            End If
        Next
        Return False
    End Function

    ' True if head hits any body segment (skip segment 0 = head itself)
    Private Function CheckSelfCollision() As Boolean
        For i As Integer = 1 To snakeLen - 1
            If snakeX(0) = snakeX(i) AndAlso snakeY(0) = snakeY(i) Then
                Return True
            End If
        Next
        Return False
    End Function

    ' ────────────────────────────────────────────────────────────
    '  FOOD
    ' ────────────────────────────────────────────────────────────

    Private Sub EatFood()
        score += 1

        ' Grow: make the next label visible if within limit
        If snakeLen < MAX_LEN Then
            ' The new tail segment already has the right position from the shift
            bodyLabels(snakeLen).Visible = True
            snakeLen += 1
        End If

        ' Speed up every 5 food items, minimum 100ms
        If score Mod 5 = 0 AndAlso Timer1.Interval > 100 Then
            Timer1.Interval -= 25
        End If

        SpawnFood()
    End Sub

    Private Sub SpawnFood()
        Randomize()
        Dim fx As Integer
        Dim fy As Integer
        Dim valid As Boolean

        Do
            ' Spawn only in the interior (1..18) so food never lands on the wall
            fx    = 1 + Int(18 * Rnd())
            fy    = 1 + Int(18 * Rnd())
            valid = True

            ' Not on snake body
            For i As Integer = 0 To snakeLen - 1
                If fx = snakeX(i) AndAlso fy = snakeY(i) Then
                    valid = False
                    Exit For
                End If
            Next

            ' Not on a bar (Block type)
            If valid AndAlso gameType = 2 Then
                For i As Integer = 0 To 29
                    If fx = bar_x(i) AndAlso fy = bar_y(i) Then
                        valid = False
                        Exit For
                    End If
                Next
            End If
        Loop Until valid

        foodX          = fx
        foodY          = fy
        food.Location  = Locate(fx, fy)
        food.Visible   = True
    End Sub

    ' ────────────────────────────────────────────────────────────
    '  RENDERING
    ' ────────────────────────────────────────────────────────────

    Private Sub RenderSnake()
        For i As Integer = 0 To snakeLen - 1
            bodyLabels(i).Location = Locate(snakeX(i), snakeY(i))
        Next
    End Sub

    Private Sub HideAllBodyLabels()
        For i As Integer = 0 To MAX_LEN
            bodyLabels(i).Visible = False
            bodyLabels(i).Location = New System.Drawing.Point(500, 500)
        Next
    End Sub

    ' ────────────────────────────────────────────────────────────
    '  GAME OVER
    ' ────────────────────────────────────────────────────────────

    Private Sub GameOver()
        Timer1.Stop()
        timerfood.Stop()
        food.Visible = False

        ' Save high score
        If score > Form1.HighScore Then
            Form1.HighScore = score
        End If

        ' Show custom Game Over form
        Dim gameOverForm As New GameOver()
        gameOverForm.SetScores(score, Form1.HighScore)
        gameOverForm.ShowDialog()

        If gameOverForm.Restart Then
            ApplySettings()
            ResetGame()
            Timer1.Start()
        Else
            Me.Close()  ' FormClosed handler shows Form1
        End If
    End Sub

    ' ────────────────────────────────────────────────────────────
    '  SETTINGS
    ' ────────────────────────────────────────────────────────────

    Private Sub ApplySettings()
        level    = Form1.SelectedLevel
        gameType = Form1.SelectedType

        Select Case level
            Case 1 : Timer1.Interval = 350
            Case 2 : Timer1.Interval = 250
            Case 3 : Timer1.Interval = 150
        End Select

        SetBarsVisible(gameType = 2)
        SetWallVisible(gameType = 1)
    End Sub

    ' Show or hide the border walls
    Private Sub SetWallVisible(ByVal show As Boolean)
        wallVisible = show
        Me.Invalidate()   ' trigger OnPaint
    End Sub

    ' Draw wall blocks directly on the form background — behind all controls
    Protected Overrides Sub OnPaintBackground(ByVal e As System.Windows.Forms.PaintEventArgs)
        MyBase.OnPaintBackground(e)
        If Not wallVisible Then Return

        Dim g        As System.Drawing.Graphics = e.Graphics
        Dim cell     As Integer = 15
        Dim wallBrush As New System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(90, 90, 90))
        Dim wallPen   As New System.Drawing.Pen(System.Drawing.Color.FromArgb(160, 160, 160), 1)

        For x As Integer = 0 To 19
            For y As Integer = 0 To 19
                If x = 0 OrElse x = 19 OrElse y = 0 OrElse y = 19 Then
                    Dim px   As Integer = cell * x
                    Dim py   As Integer = 285 - cell * y
                    Dim rect As New System.Drawing.Rectangle(px, py, cell, cell)
                    g.FillRectangle(wallBrush, rect)
                    g.DrawRectangle(wallPen, rect)
                End If
            Next
        Next

        wallBrush.Dispose()
        wallPen.Dispose()
    End Sub

    Private Sub SetBarsVisible(ByVal show As Boolean)
        bar1.Visible  = show : bar2.Visible  = show : bar3.Visible  = show
        bar4.Visible  = show : bar5.Visible  = show : bar6.Visible  = show
        bar7.Visible  = show : bar8.Visible  = show : bar9.Visible  = show
        bar10.Visible = show : bar11.Visible = show : bar12.Visible = show
        bar13.Visible = show : bar14.Visible = show : bar15.Visible = show
        bar16.Visible = show : bar17.Visible = show : bar18.Visible = show
        bar19.Visible = show : bar20.Visible = show : bar21.Visible = show
        bar22.Visible = show : bar23.Visible = show : bar24.Visible = show
        bar25.Visible = show : bar26.Visible = show : bar27.Visible = show
        bar28.Visible = show : bar29.Visible = show : bar30.Visible = show
    End Sub

    Private Sub UpdateTitle()
        Dim lvl  As String = If(level = 1, "Easy", If(level = 2, "Medium", "Hard"))
        Dim typ  As String = If(gameType = 1, "Full Border", If(gameType = 2, "Block", "Full Open"))
        Me.Text = "Snake  |  " & lvl & "  |  " & typ & "  |  Score: " & score
    End Sub

    ' ────────────────────────────────────────────────────────────
    '  COORDINATE HELPERS
    ' ────────────────────────────────────────────────────────────

    ' Grid cell (x,y) → pixel Point on the form
    ' Grid: x=0..19 left→right, y=0..19 bottom→top
    Private Function Locate(ByVal x As Integer, ByVal y As Integer) As System.Drawing.Point
        Return New System.Drawing.Point(15 * x, 285 - 15 * y)
    End Function

    Private Function delocateX(ByVal px As Integer) As Integer
        Return px \ 15
    End Function

    Private Function delocateY(ByVal py As Integer) As Integer
        Return (285 - py) \ 15
    End Function

    ' ────────────────────────────────────────────────────────────
    '  BAR POSITIONS
    ' ────────────────────────────────────────────────────────────

    Private Sub set_bar_positions()
        bar_x(0)  = delocateX(bar1.Left)  : bar_y(0)  = delocateY(bar1.Top)
        bar_x(1)  = delocateX(bar2.Left)  : bar_y(1)  = delocateY(bar2.Top)
        bar_x(2)  = delocateX(bar3.Left)  : bar_y(2)  = delocateY(bar3.Top)
        bar_x(3)  = delocateX(bar4.Left)  : bar_y(3)  = delocateY(bar4.Top)
        bar_x(4)  = delocateX(bar5.Left)  : bar_y(4)  = delocateY(bar5.Top)
        bar_x(5)  = delocateX(bar6.Left)  : bar_y(5)  = delocateY(bar6.Top)
        bar_x(6)  = delocateX(bar7.Left)  : bar_y(6)  = delocateY(bar7.Top)
        bar_x(7)  = delocateX(bar8.Left)  : bar_y(7)  = delocateY(bar8.Top)
        bar_x(8)  = delocateX(bar9.Left)  : bar_y(8)  = delocateY(bar9.Top)
        bar_x(9)  = delocateX(bar10.Left) : bar_y(9)  = delocateY(bar10.Top)
        bar_x(10) = delocateX(bar11.Left) : bar_y(10) = delocateY(bar11.Top)
        bar_x(11) = delocateX(bar12.Left) : bar_y(11) = delocateY(bar12.Top)
        bar_x(12) = delocateX(bar13.Left) : bar_y(12) = delocateY(bar13.Top)
        bar_x(13) = delocateX(bar14.Left) : bar_y(13) = delocateY(bar14.Top)
        bar_x(14) = delocateX(bar15.Left) : bar_y(14) = delocateY(bar15.Top)
        bar_x(15) = delocateX(bar16.Left) : bar_y(15) = delocateY(bar16.Top)
        bar_x(16) = delocateX(bar17.Left) : bar_y(16) = delocateY(bar17.Top)
        bar_x(17) = delocateX(bar18.Left) : bar_y(17) = delocateY(bar18.Top)
        bar_x(18) = delocateX(bar19.Left) : bar_y(18) = delocateY(bar19.Top)
        bar_x(19) = delocateX(bar20.Left) : bar_y(19) = delocateY(bar20.Top)
        bar_x(20) = delocateX(bar21.Left) : bar_y(20) = delocateY(bar21.Top)
        bar_x(21) = delocateX(bar22.Left) : bar_y(21) = delocateY(bar22.Top)
        bar_x(22) = delocateX(bar23.Left) : bar_y(22) = delocateY(bar23.Top)
        bar_x(23) = delocateX(bar24.Left) : bar_y(23) = delocateY(bar24.Top)
        bar_x(24) = delocateX(bar25.Left) : bar_y(24) = delocateY(bar25.Top)
        bar_x(25) = delocateX(bar26.Left) : bar_y(25) = delocateY(bar26.Top)
        bar_x(26) = delocateX(bar27.Left) : bar_y(26) = delocateY(bar27.Top)
        bar_x(27) = delocateX(bar28.Left) : bar_y(27) = delocateY(bar28.Top)
        bar_x(28) = delocateX(bar29.Left) : bar_y(28) = delocateY(bar29.Top)
        bar_x(29) = delocateX(bar30.Left) : bar_y(29) = delocateY(bar30.Top)
    End Sub

    ' ────────────────────────────────────────────────────────────
    '  INPUT
    ' ────────────────────────────────────────────────────────────

    Private Sub game_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown

        If key_pressed Then Return   ' one direction change per tick

        Select Case e.KeyCode
            Case Keys.Up
                If Not kdown Then
                    kup = True : kdown = False : kleft = False : kright = False
                    key_pressed = True
                End If
            Case Keys.Down
                If Not kup Then
                    kup = False : kdown = True : kleft = False : kright = False
                    key_pressed = True
                End If
            Case Keys.Left
                If Not kright Then
                    kup = False : kdown = False : kleft = True : kright = False
                    key_pressed = True
                End If
            Case Keys.Right
                If Not kleft Then
                    kup = False : kdown = False : kleft = False : kright = True
                    key_pressed = True
                End If
            Case Keys.P
                If Timer1.Enabled Then
                    Timer1.Stop()
                Else
                    Timer1.Start()
                End If
        End Select

    End Sub

    ' ────────────────────────────────────────────────────────────
    '  FORM EVENTS
    ' ────────────────────────────────────────────────────────────

    Private Sub game_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        Form1.Show()
    End Sub

    ' timerfood is no longer used but kept to avoid designer errors
    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles timerfood.Tick
        timerfood.Stop()
    End Sub

End Class
