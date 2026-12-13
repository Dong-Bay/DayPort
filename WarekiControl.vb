Imports System.Globalization
Public Class WarekiControl

    Private _owner As MainForm

    Public Sub New(owner As MainForm)

        InitializeComponent()

        _owner = owner

    End Sub

    Private Sub Wareki_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        RefreshWareki(_owner.SelectedDate)

    End Sub

    Private Sub RefreshWareki(baseDate As Date)

        lstWareki.Items.Clear()

        Dim culture As New CultureInfo("ja-JP", True)

        culture.DateTimeFormat.Calendar = New JapaneseCalendar()

        Dim calendar As JapaneseCalendar = DirectCast(culture.DateTimeFormat.Calendar, JapaneseCalendar)

        Dim baseYear As Integer = baseDate.Year

        Dim currentIndex As Integer = -1

        For i = -30 To 30

            Dim y = baseYear + i

            Dim d As New Date(y, 4, 1)

            Dim eraName = d.ToString("gg", culture)

            Dim eraYear = calendar.GetYear(d)

            Dim text = $"{eraName}{eraYear:00}年 = {y}"

            If i = 0 Then

                text &= " ← 基準日"

                currentIndex = lstWareki.Items.Count

            ElseIf i > 0 Then

                text &= $" 　 +{i}"

            End If

            lstWareki.Items.Add(text)

        Next

        If currentIndex >= 4 Then

            lstWareki.TopIndex = currentIndex - 4

        End If

    End Sub

    Private Sub lstWareki_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstWareki.DrawItem

        If e.Index < 0 Then Return

        Dim txt =
            lstWareki.Items(e.Index).ToString()

        Dim backColor As Color

        If txt.Contains("← 基準日") Then

            backColor = Color.LemonChiffon

        ElseIf e.Index Mod 2 = 0 Then

            backColor = Color.White

        Else

            backColor = Color.WhiteSmoke

        End If

        Using br As New SolidBrush(backColor)

            e.Graphics.FillRectangle(
                br,
                e.Bounds
            )

        End Using

        TextRenderer.DrawText(
            e.Graphics,
            txt,
            e.Font,
            e.Bounds,
            Color.Black,
            TextFormatFlags.Left
        )

    End Sub


    Public Sub SetSelectedDate(target As Date)

        RefreshWareki(target)

    End Sub

End Class
