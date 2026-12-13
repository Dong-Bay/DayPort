Imports System.Windows.Forms
Imports System.Linq
Public Class MainForm
	Const COLLAPSED_HEIGHT As Integer = 325
	Const EXPANDED_HEIGHT As Integer = 490
	Private isExpanded As Boolean = False
	Private hideCount As Integer = 0
	Private _scheduleControl As New ScheduleControl(Me)
	Private _payDayControl As New PayDayControl(Me)
	Private _warekiControl As New WarekiControl(Me)
	Private _currentPage As Integer = 0
	Public EventList As New List(Of DayPortEvent)

	Public ReadOnly Property SelectedDate As Date
		Get
			Return MonthCalendar1.SelectionStart
		End Get
	End Property


	Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		'Me.Visible = False

		hoverTimer.Interval = 250
		hoverTimer.Start()
		hideTimer.Interval = 250
		hideTimer.Start()
		KeyPreview = True

		labelFiscal.Text = $"※ 年度末まであと {DaysToFiscalYearEnd(Date.Today)} 日"

		ListBoxAgenda.Items.Clear()

		LoadTemp()
		RefreshAgenda()

		_scheduleControl.Dock = DockStyle.Fill

		ShowPage(0)

		Me.Height = COLLAPSED_HEIGHT

		pnlToolArea.Visible = False

	End Sub

	Private Sub MainForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown

		Me.Hide()

	End Sub

	Private Sub ShowDashboard()

		Dim area =
		Screen.PrimaryScreen.WorkingArea

		Me.Location =
		New Point(
			area.Left,
			area.Top
		)

		Me.Show()

	End Sub

	Private Sub hideTimer_Tick(sender As Object, e As EventArgs) Handles hideTimer.Tick
		If Not Me.Visible Then Exit Sub

		Dim overMain =
		Me.Bounds.Contains(
			Cursor.Position
		)

		If overMain Then

			hideCount = 0

		Else

			hideCount += 1

		End If

		If hideCount >= 4 Then

			pnlToolArea.Visible = False

			Me.Height = COLLAPSED_HEIGHT

			isExpanded = False

			Me.Hide()

			hideCount = 0

		End If

	End Sub

	Private Sub hoverTimer_Tick(sender As Object, e As EventArgs) Handles hoverTimer.Tick

		Dim area = Screen.FromControl(Me).WorkingArea
		Dim pos = Cursor.Position

		If pos.X <= area.Left + 40 AndAlso pos.Y <= area.Top + 40 Then
			ShowDashboard()
		End If

	End Sub

	Protected Overrides Sub OnKeyDown(e As KeyEventArgs)

		If e.KeyCode = Keys.Escape Then

			SaveTemp()
			Me.Close()

		End If

		MyBase.OnKeyDown(e)

	End Sub

	Private Sub ToggleExpand()

		If isExpanded Then

			pnlToolArea.Visible = False

			Me.Height = COLLAPSED_HEIGHT

		Else


			hideCount = 0

			pnlToolArea.Visible = True

			Me.Height = EXPANDED_HEIGHT

		End If

		isExpanded = Not isExpanded

	End Sub

	Private Sub MonthCalendar1_DateChanged(sender As Object, e As DateRangeEventArgs) Handles MonthCalendar1.DateChanged

		labelFiscal.Text = $"※ 年度末まであと {DaysToFiscalYearEnd(e.Start)} 日"
		RefreshAgenda()

		_scheduleControl.SetSelectedDate(MonthCalendar1.SelectionStart)
		_payDayControl.SetSelectedDate(MonthCalendar1.SelectionStart)
		_warekiControl.SetSelectedDate(MonthCalendar1.SelectionStart)

	End Sub

	Private Sub RefreshHolidayList(targetDate As Date)

		ListBoxAgenda.Items.Clear()

		Dim firstDay As New Date(
		targetDate.Year,
		targetDate.Month,
		1
	)

		For i As Integer = 0 To 30

			Dim d = firstDay.AddDays(i)

			If d.Month <> targetDate.Month Then Exit For

			Dim holiday = IsHoliday(d)

			If holiday <> "" Then

				ListBoxAgenda.Items.Add(
				$"{d:MM/dd} ({d:ddd}) {holiday}"
			)

			End If

		Next

	End Sub

	Private Sub MainForm_MouseUp(sender As Object, e As MouseEventArgs) Handles Me.MouseUp

		If e.Button <> MouseButtons.Right Then Return

		If isExpanded Then Return

		ToggleExpand()

	End Sub

	Private Sub ListBoxAgenda_MouseUp(sender As Object, e As MouseEventArgs) Handles ListBoxAgenda.MouseUp

		If e.Button = MouseButtons.Right Then

			ToggleExpand()

		End If

	End Sub


	Public Sub RefreshAgenda()

		ListBoxAgenda.Items.Clear()

		ListBoxAgenda.Items.Add("<今月の祝日>")

		Dim targetDate =
		MonthCalendar1.SelectionStart

		'祝日
		For i As Integer = 0 To 30

			Dim d As Date =
			New Date(targetDate.Year,
					 targetDate.Month,
					 1).AddDays(i)

			If d.Month <> targetDate.Month Then Exit For

			Dim holiday = IsHoliday(d)

			If holiday <> "" Then

				ListBoxAgenda.Items.Add(
				$"{d:MM/dd} ({d:ddd}) {holiday}"
			)

			End If

		Next

		Dim hasEvent As Boolean = False

		For Each ev In EventList

			If ev.EventDate.Year = targetDate.Year AndAlso
			   ev.EventDate.Month = targetDate.Month Then

				hasEvent = True
				Exit For

			End If

		Next
		If hasEvent Then

			ListBoxAgenda.Items.Add("")
			ListBoxAgenda.Items.Add("＜今月の予定＞")

			For Each ev In EventList.OrderBy(Function(x) x.SortDateTime)

				If ev.EventDate.Year = targetDate.Year AndAlso
				   ev.EventDate.Month = targetDate.Month Then

					If ev.IsAllDay Then

						ListBoxAgenda.Items.Add($"{ev.EventDate:MM/dd} ({ev.EventDate:ddd}) {ev.Title}")

					Else

						ListBoxAgenda.Items.Add($"{ev.EventDate:MM/dd} ({ev.EventDate:ddd}) {ev.StartTime}-{ev.EndTime} {ev.Title}")

					End If

				End If

			Next

		End If

	End Sub



	Private Sub ListBoxAgenda_DoubleClick(sender As Object, e As EventArgs) Handles ListBoxAgenda.DoubleClick

		If ListBoxAgenda.SelectedIndex = -1 Then Exit Sub

		Dim txt As String =
		ListBoxAgenda.SelectedItem.ToString()

		If MessageBox.Show(
		"この予定を削除しますか？",
		txt,
		MessageBoxButtons.YesNo
	) <> DialogResult.Yes Then Exit Sub

		For i As Integer = EventList.Count - 1 To 0 Step -1

			Dim ev = EventList(i)

			Dim evText As String

			If ev.IsAllDay Then

				evText =
				$"{ev.EventDate:MM/dd} ({ev.EventDate:ddd}) {ev.Title}"

			Else

				evText =
				$"{ev.EventDate:MM/dd} ({ev.EventDate:ddd}) {ev.StartTime}-{ev.EndTime} {ev.Title}"

			End If

			If evText = txt Then

				EventList.RemoveAt(i)

				Exit For

			End If

		Next

		SaveTemp()
		RefreshAgenda()

	End Sub

	Public Sub SaveTemp()

		Dim path =
		Application.StartupPath & "\DayPort.tmp"

		Using sw As New IO.StreamWriter(path, False)

			For Each ev In EventList

				sw.WriteLine(
				$"{ev.EventDate:yyyy/MM/dd}|{ev.Title}|{ev.IsAllDay}|{ev.StartTime}|{ev.EndTime}"
			)

			Next

		End Using

	End Sub


	Private Sub LoadTemp()

		If EventList Is Nothing Then

			EventList = New List(Of DayPortEvent)

		End If

		Dim path = Application.StartupPath & "\DayPort.tmp"

		If Not IO.File.Exists(path) Then Exit Sub

		EventList.Clear()

		For Each line In IO.File.ReadAllLines(path)

			Dim data = line.Split("|"c)

			If data.Length >= 5 Then

				Dim ev As New DayPortEvent

				ev.EventDate = Date.Parse(data(0))
				ev.Title = data(1)
				ev.IsAllDay = Boolean.Parse(data(2))
				ev.StartTime = data(3)
				ev.EndTime = data(4)

				EventList.Add(ev)

			End If

		Next

	End Sub

	Private Sub ShowPage(index As Integer)

		pnlToolArea.Controls.Clear()

		index = Math.Max(0, Math.Min(index, 2))

		_currentPage = index

		Select Case index

			Case 0
				pnlToolArea.Controls.Add(
				_scheduleControl
			)

			Case 1
				pnlToolArea.Controls.Add(
				_payDayControl
			)

			Case 2
				pnlToolArea.Controls.Add(
				_warekiControl
			)

		End Select

		UpdatePageIndicator(index)

	End Sub

	Private Sub UpdatePageIndicator(index As Integer)

		Dim labels = {
		lblSchedule,
		lblPayDay,
		lblWareki
	}

		For Each lbl In labels

			lbl.LinkColor = Color.DimGray
			lbl.Text = "○"

		Next

		labels(index).LinkColor = Color.Black
		labels(index).Text = "●"

	End Sub

	Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)

		If (ModifierKeys And Keys.Control) = Keys.Control Then

			If e.Delta > 0 Then

				ShowPage(_currentPage - 1)

			Else

				ShowPage(_currentPage + 1)

			End If

			Return

		End If

		MyBase.OnMouseWheel(e)

	End Sub


	Private Sub lblSchedule_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblSchedule.LinkClicked
		ShowPage(0)
	End Sub

	Private Sub lblPayDay_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblPayDay.LinkClicked
		ShowPage(1)
	End Sub

	Private Sub lblWareki_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblWareki.LinkClicked
		ShowPage(2)
	End Sub
End Class
