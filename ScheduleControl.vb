Public Class ScheduleControl


	Private _owner As MainForm

	Public Sub New(owner As MainForm)

		InitializeComponent()

		_owner = owner

	End Sub

	Private Sub ScheduleControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load

		allDayCheck.Checked = True
		txtStart.Text = "0900"
		txtEnd.Text = "1500"
		txtStart.Enabled = False
		txtEnd.Enabled = False
		LabelDate.Text = "予定日：" & _owner.SelectedDate.ToString("yyyy/MM/dd(ddd)")


	End Sub


	Public Sub SetSelectedDate(target As Date)

		LabelDate.Text = "予定日：" & target.ToString("yyyy/MM/dd(ddd)")

	End Sub

	Private Sub ResetInputForm()

		txtTitle.Text = ""

		allDayCheck.Checked = True

		txtStart.Text = "0900"
		txtEnd.Text = "1500"

		txtTitle.Focus()

	End Sub

	Private Sub allDayCheck_CheckedChanged(sender As Object, e As EventArgs)

		txtStart.Enabled = Not allDayCheck.Checked
		txtEnd.Enabled = Not allDayCheck.Checked

	End Sub


	Private Sub txtTime_KeyPress(sender As Object, e As KeyPressEventArgs)

		If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then

			e.Handled = True

		End If

	End Sub

	Private Sub txtStart_Leave(sender As Object, e As EventArgs)

		If txtStart.Text <> "" Then

			txtStart.Text =
			Val(txtStart.Text).ToString("0000")

		End If

	End Sub


	Private Sub txtEnd_Leave(sender As Object, e As EventArgs)

		If txtEnd.Text <> "" Then

			txtEnd.Text =
			Val(txtEnd.Text).ToString("0000")

		End If

	End Sub

	Private Sub allDayCheck_KeyDown(sender As Object, e As KeyEventArgs)

		If e.KeyCode = Keys.Enter Then

			allDayCheck.Checked =
			Not allDayCheck.Checked

			e.Handled = True

		End If

	End Sub

	Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click

		Dim ev As New DayPortEvent

		ev.EventDate = _owner.MonthCalendar1.SelectionStart
		ev.Title = txtTitle.Text
		ev.IsAllDay = allDayCheck.Checked
		ev.StartTime = txtStart.Text
		ev.EndTime = txtEnd.Text

		_owner.EventList.Add(ev)
		_owner.SaveTemp()

		_owner.RefreshAgenda()
		ResetInputForm()
	End Sub


	Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click

		ExportICS()

		If MessageBox.Show("出力後にクリアしますか？", "ICS出力", MessageBoxButtons.YesNo) = DialogResult.Yes Then

			_owner.EventList.Clear()

			_owner.SaveTemp()

			_owner.RefreshAgenda()

		End If
		MessageBox.Show("ダウンロードフォルダに出力しました。", "ICS出力")
	End Sub

	Private Sub ExportICS()

		If _owner.EventList.Count = 0 Then

			MessageBox.Show(
		"出力する予定がありません。",
		"DayPort",
		MessageBoxButtons.OK,
		MessageBoxIcon.Information
	)

			Exit Sub

		End If

		Dim downloadFolder As String = IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")
		Dim path As String = IO.Path.Combine(downloadFolder, $"DayPort_{Date.Now:yyyyMMdd_HHmmss}.ics")

		Using sw As New IO.StreamWriter(
		path,
		False,
		System.Text.Encoding.UTF8)

			sw.WriteLine("BEGIN:VCALENDAR")
			sw.WriteLine("VERSION:2.0")
			sw.WriteLine("PRODID:-//DayPort//JP//")

			For Each ev In _owner.EventList

				sw.WriteLine("BEGIN:VEVENT")

				sw.WriteLine($"UID:{Guid.NewGuid()}")

				sw.WriteLine($"DTSTAMP:{Date.UtcNow:yyyyMMddTHHmmssZ}")

				sw.WriteLine($"SUMMARY:{ev.Title}")


				sw.WriteLine("TRANSP:TRANSPARENT")
				If ev.IsAllDay Then

					sw.WriteLine($"DTSTART;VALUE=DATE:{ev.EventDate:yyyyMMdd}")

					sw.WriteLine($"DTEND;VALUE=DATE:{ev.EventDate.AddDays(1):yyyyMMdd}")

				Else

					Dim startDt As Date =
					Date.Parse(
						$"{ev.EventDate:yyyy/MM/dd} " &
						$"{ev.StartTime.Substring(0, 2)}:" &
						$"{ev.StartTime.Substring(2, 2)}"
					)

					Dim endDt As Date =
					Date.Parse(
						$"{ev.EventDate:yyyy/MM/dd} " &
						$"{ev.EndTime.Substring(0, 2)}:" &
						$"{ev.EndTime.Substring(2, 2)}"
					)

					sw.WriteLine(
					$"DTSTART:{startDt:yyyyMMddTHHmmss}"
				)

					sw.WriteLine(
					$"DTEND:{endDt:yyyyMMddTHHmmss}"
				)

				End If

				sw.WriteLine("END:VEVENT")

			Next

			sw.WriteLine("END:VCALENDAR")

		End Using

	End Sub
End Class
