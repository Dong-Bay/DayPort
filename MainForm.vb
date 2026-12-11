Imports System.Windows.Forms
Imports System.Linq
Public Class MainForm
	Private EventList As New List(Of DayPortEvent)
	Private isExpanded As Boolean = False
	Private Const COLLAPSED_HEIGHT As Integer = 325
	Private Const EXPANDED_HEIGHT As Integer = 485
	Private hideCount As Integer = 0

	Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		'Me.Visible = False

		Me.Height = COLLAPSED_HEIGHT

		hoverTimer.Interval = 250
		hoverTimer.Start()
		hideTimer.Interval = 250
		hideTimer.Start()
		KeyPreview = True

		labelFiscal.Text = $"※ 年度末まであと {DaysToFiscalYearEnd(Date.Today)} 日"

		ListBoxAgenda.Items.Clear()

		LoadTemp()
		RefreshAgenda()
		allDayCheck.Checked = True
		txtStart.Text = "0900"
		txtEnd.Text = "1500"
		txtStart.Enabled = False
		txtEnd.Enabled = False
		LabelDate.Text = "予定日：" & MonthCalendar1.SelectionStart.ToString("yyyy/MM/dd(ddd)")

	End Sub

	Private Sub MainForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown

		Me.Hide()

	End Sub

	Private Sub ShowDashboard()

		'If Me.Visible = False Then

		Me.Location = New Point(Screen.PrimaryScreen.WorkingArea.Right - Me.Width, Screen.PrimaryScreen.WorkingArea.Top)

		Me.Show()

		'End If

	End Sub

	Private Sub hideTimer_Tick(sender As Object, e As EventArgs) Handles hideTimer.Tick
		If Not Me.Visible Then Exit Sub

		If Me.Bounds.Contains(Cursor.Position) Then

			hideCount = 0

		Else

			hideCount += 1

			If hideCount >= 4 Then

				Me.Hide()

				If isExpanded Then
					ToggleExpand()
				End If

				hideCount = 0

			End If

		End If
	End Sub

	Private Sub hoverTimer_Tick(sender As Object, e As EventArgs) Handles hoverTimer.Tick

		Dim area = Screen.FromControl(Me).WorkingArea
		Dim pos = Cursor.Position

		If pos.X >= area.Right - 20 AndAlso
			pos.Y <= area.Top + 20 Then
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

	Private Sub MonthCalendar1_DateChanged(sender As Object, e As DateRangeEventArgs) Handles MonthCalendar1.DateChanged

		labelFiscal.Text = $"※ 年度末まであと {DaysToFiscalYearEnd(e.Start)} 日"
		LabelDate.Text = "予定日：" & MonthCalendar1.SelectionStart.ToString("yyyy/MM/dd(ddd)")
		RefreshAgenda()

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

		If e.Button = MouseButtons.Right Then

			ToggleExpand()

		End If

	End Sub

	Private Sub ListBoxAgenda_MouseUp(sender As Object, e As MouseEventArgs) Handles ListBoxAgenda.MouseUp

		If e.Button = MouseButtons.Right Then

			ToggleExpand()

		End If

	End Sub

	Private Sub ToggleExpand()

		If isExpanded Then

			Me.Height = COLLAPSED_HEIGHT

		Else

			Me.Height = EXPANDED_HEIGHT
			txtTitle.Focus()

		End If

		isExpanded = Not isExpanded

	End Sub

	Private Sub allDayCheck_CheckedChanged(sender As Object, e As EventArgs) Handles allDayCheck.CheckedChanged

		txtStart.Enabled = Not allDayCheck.Checked
		txtEnd.Enabled = Not allDayCheck.Checked

	End Sub


	Private Sub txtTime_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtStart.KeyPress, txtEnd.KeyPress

		If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then

			e.Handled = True

		End If

	End Sub

	Private Sub txtStart_Leave(sender As Object, e As EventArgs) Handles txtStart.Leave

		If txtStart.Text <> "" Then

			txtStart.Text =
			Val(txtStart.Text).ToString("0000")

		End If

	End Sub


	Private Sub txtEnd_Leave(sender As Object, e As EventArgs) Handles txtEnd.Leave

		If txtEnd.Text <> "" Then

			txtEnd.Text =
			Val(txtEnd.Text).ToString("0000")

		End If

	End Sub

	Private Sub allDayCheck_KeyDown(sender As Object, e As KeyEventArgs) Handles allDayCheck.KeyDown

		If e.KeyCode = Keys.Enter Then

			allDayCheck.Checked =
			Not allDayCheck.Checked

			e.Handled = True

		End If

	End Sub

	Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click

		Dim ev As New DayPortEvent

		ev.EventDate = MonthCalendar1.SelectionStart
		ev.Title = txtTitle.Text
		ev.IsAllDay = allDayCheck.Checked
		ev.StartTime = txtStart.Text
		ev.EndTime = txtEnd.Text

		EventList.Add(ev)
		SaveTemp()

		RefreshAgenda()
		ResetInputForm()
	End Sub

	Private Sub RefreshAgenda()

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

	Private Sub ResetInputForm()

		txtTitle.Text = ""

		allDayCheck.Checked = True

		txtStart.Text = "0900"
		txtEnd.Text = "1500"

		txtTitle.Focus()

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

	Private Sub SaveTemp()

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

		Dim path =
		Application.StartupPath & "\DayPort.tmp"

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


	Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click

		ExportICS()

		If MessageBox.Show("出力後にクリアしますか？", "ICS出力", MessageBoxButtons.YesNo) = DialogResult.Yes Then

			EventList.Clear()

			SaveTemp()

			RefreshAgenda()

		End If
		MessageBox.Show("ダウンロードフォルダに出力しました。", "ICS出力")
	End Sub

	Private Sub ExportICS()

		If EventList.Count = 0 Then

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

			For Each ev In EventList

				sw.WriteLine("BEGIN:VEVENT")

				sw.WriteLine(
				$"UID:{Guid.NewGuid()}"
			)

				sw.WriteLine(
				$"DTSTAMP:{Date.UtcNow:yyyyMMddTHHmmssZ}"
			)

				sw.WriteLine(
				$"SUMMARY:{ev.Title}"
			)

				If ev.IsAllDay Then

					sw.WriteLine(
					$"DTSTART;VALUE=DATE:{ev.EventDate:yyyyMMdd}"
				)

					sw.WriteLine(
					$"DTEND;VALUE=DATE:{ev.EventDate.AddDays(1):yyyyMMdd}"
				)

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

	''' <summary>
	''' 指定日の属する年度末までの日数を返します。
	''' </summary>
	Public Function DaysToFiscalYearEnd(targetDate As Date) As Integer

		Dim fiscalEnd As Date

		If targetDate.Month >= 4 Then
			fiscalEnd = New Date(targetDate.Year + 1, 3, 31)
		Else
			fiscalEnd = New Date(targetDate.Year, 3, 31)
		End If

		Return (fiscalEnd - targetDate.Date).Days

	End Function


	''' <summary>
	''' この日付が祝日かどうかを調べます。祝日が増えたらここに書き足してください。現在は年末年始の閉庁期間も祝日に含めて処理をしています。
	''' </summary>
	''' <param name="moment">日付。</param>
	''' <returns>moment が祝日の場合は祝日の名前の文字列を返します。
	''' それ以外は返り値無し。</returns>
	Public Function IsHoliday(moment As Date) As String
		IsHoliday = ""
		Dim year As Integer = moment.Year
		Dim month As Integer = moment.Month
		Dim day As Integer = moment.Day
		Dim tday As Integer = 0
		'tdayは簡易計算に使用しています

		Select Case moment.Month
			Case 1
				' 元日
				If day = 1 And year >= 1949 Then IsHoliday = "元日" : Exit Function
				' 閉庁期間追記。三が日はとりあえず回避しておく（諸冨）。
				If day = 2 And year >= 1949 Then IsHoliday = "閉庁期間" : Exit Function
				If day = 3 And year >= 1949 Then IsHoliday = "閉庁期間" : Exit Function
				' 1949-1999 までは 15日が成人の日
				If day = 15 And year >= 1949 And year < 2000 Then IsHoliday = "成人の日" : Exit Function
				' 2000年以降は第2月曜日が成人の日
				If moment.DayOfWeek = DayOfWeek.Monday And day > 7 And day < 15 And year >= 2000 Then IsHoliday = "成人の日" : Exit Function
				' 振り替え休日は 1973年4月に施行
				' 月曜日の場合、前日が休日かどうかを再帰で判定する
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" And IsHoliday(moment.AddDays(-1)) <> "閉庁期間" Then IsHoliday = "振替休日"
			Case 2
				' 建国記念の日 2/11 1967年より
				If day = 11 And year >= 1967 Then IsHoliday = "建国記念の日" : Exit Function
				' 2/23 天皇誕生日。
				If year > 2019 And day = 23 Then IsHoliday = "天皇誕生日" : Exit Function
				' 1989年は昭和天皇崩御の年
				If year = 1989 And day = 24 Then IsHoliday = "昭和天皇の大喪の礼" : Exit Function
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
			Case 3
				' 春分の日簡易計算
				If year >= 1851 And year <= 1899 Then tday = Math.Floor(19.8277 + 0.242194 * (year - 1980) - Math.Floor((year - 1980) / 4))
				If year >= 1900 And year <= 1979 Then tday = Math.Floor(20.8357 + 0.242194 * (year - 1980) - Math.Floor((year - 1980) / 4))
				If year >= 1980 And year <= 2099 Then tday = Math.Floor(20.8431 + 0.242194 * (year - 1980) - Math.Floor((year - 1980) / 4))
				If year >= 2100 And year <= 2150 Then tday = Math.Floor(21.851 + 0.242194 * (year - 1980) - Math.Floor((year - 1980) / 4))
				If day = tday Then IsHoliday = "春分の日" : Exit Function
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
			Case 4
				' 昭和天皇崩御までは天皇誕生日
				If year >= 1949 And year <= 1988 And day = 29 Then IsHoliday = "天皇誕生日" : Exit Function
				' 平成以降はみどりの日に
				If year >= 1989 And year <= 2006 And day = 29 Then IsHoliday = "みどりの日" : Exit Function
				' 平成19年以降は昭和の日に
				If year >= 2007 And day = 29 Then IsHoliday = "昭和の日" : Exit Function
				' 1959/4/10 は明仁親王結婚の儀
				If year = 1959 And day = 10 Then IsHoliday = "皇太子明仁親王の結婚の儀" : Exit Function
				' 2019/4/30 は天皇の即位の影響で国民の休日
				If year = 2019 And day = 30 Then IsHoliday = "国民の休日" : Exit Function
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
			Case 5
				' 2019/5/1 は即位の日
				If year = 2019 And day = 1 Then IsHoliday = "天皇即位の日" : Exit Function
				' 2019/5/2 は天皇の即位の影響で国民の休日
				If year = 2019 And day = 2 Then IsHoliday = "国民の休日" : Exit Function
				' 3日は憲法記念日
				If year >= 1949 And day = 3 Then IsHoliday = "憲法記念日" : Exit Function
				' 4日は日、月でない限りは国民の休日(3日が憲法記念日だから)
				If year >= 1986 And year <= 2006 And day = 4 And moment.DayOfWeek <> DayOfWeek.Sunday And moment.DayOfWeek <> DayOfWeek.Monday Then IsHoliday = "国民の休日"
				' 4日は平成19年以降みどりの日
				If year >= 2007 And day = 4 Then IsHoliday = "みどりの日" : Exit Function
				' 5日はこどもの日
				If year >= 1949 And day = 5 Then IsHoliday = "こどもの日" : Exit Function
				' 6日が振り替え休日になるケース
				If moment.DayOfWeek = DayOfWeek.Tuesday And year >= 2007 And day = 6 Then IsHoliday = "振替休日" : Exit Function
				If moment.DayOfWeek = DayOfWeek.Wednesday And year >= 2007 And day = 6 Then IsHoliday = "振替休日" : Exit Function
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
			Case 6
				' 1993/6/9 6月に初めての休日
				If year = 1993 And day = 9 Then IsHoliday = "皇太子徳仁親王の結婚の儀" : Exit Function
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
			Case 7
				' オリンピック延期なので2021年は海の日とスポーツの日が動きます。
				If year = 2021 And day = 22 Then IsHoliday = "海の日" : Exit Function
				If year = 2021 And day = 23 Then IsHoliday = "スポーツの日" : Exit Function
				' 2020年に限り海の日とスポーツの日が動きます。
				If year = 2020 And day = 23 Then IsHoliday = "海の日" : Exit Function
				If year = 2020 And day = 24 Then IsHoliday = "スポーツの日" : Exit Function
				' 1996年より 7/20 が海の日
				If year >= 1996 And year <= 2002 And day = 20 Then IsHoliday = "海の日" : Exit Function
				' ハッピーマンデー法 2003年からは第3月曜日が海の日
				If year >= 2003 And year <> 2020 And year <> 2021 And moment.DayOfWeek = DayOfWeek.Monday And day > 14 And day < 22 Then IsHoliday = "海の日" : Exit Function
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
			Case 8
				' オリンピックの影響で2021年のみ8/8は山の日
				If year = 2021 And day = 8 Then IsHoliday = "山の日" : Exit Function
				' 2020年のみ8/10は山の日
				If year = 2020 And day = 10 Then IsHoliday = "山の日" : Exit Function
				' 2016年より8/11は山の日
				If year >= 2016 And year <> 2020 And year <> 2021 And day = 11 Then IsHoliday = "山の日" : Exit Function
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
			Case 9
				' 2002年までは 9/15 敬老の日
				If year >= 1966 And year <= 2002 And day = 15 Then IsHoliday = "敬老の日" : Exit Function
				' ハッピーマンデー法 2003年からは第3月曜日が敬老の日
				If moment.DayOfWeek = DayOfWeek.Monday And day > 14 And day < 22 And year >= 2003 Then IsHoliday = "敬老の日" : Exit Function
				' 秋分の日は簡易計算
				If year >= 1851 And year <= 1899 Then tday = Math.Floor(22.2588 + 0.242194 * (year - 1980) - Math.Floor((year - 1980) / 4))
				If year >= 1900 And year <= 1979 Then tday = Math.Floor(23.2588 + 0.242194 * (year - 1980) - Math.Floor((year - 1980) / 4))
				If year >= 1980 And year <= 2099 Then tday = Math.Floor(23.2488 + 0.242194 * (year - 1980) - Math.Floor((year - 1980) / 4))
				If year >= 2100 And year <= 2150 Then tday = Math.Floor(24.2488 + 0.242194 * (year - 1980) - Math.Floor((year - 1980) / 4))
				If day = tday Then IsHoliday = "秋分の日" : Exit Function
				' 当日が火曜日で、次の水曜日が秋分の日だった場合、国民の休日。
				If moment.DayOfWeek = DayOfWeek.Tuesday AndAlso day + 1 = tday Then IsHoliday = "国民の休日" : Exit Function
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
			Case 10
				' 1999年までは10/10が体育の日。東京オリンピックに因んで。
				If year >= 1966 And year <= 1999 And day = 10 Then IsHoliday = "体育の日" : Exit Function
				' 2000年以降は10月第2月曜日
				If year < 2020 And year >= 2000 And moment.DayOfWeek = DayOfWeek.Monday And day > 7 And day < 15 Then IsHoliday = "体育の日" : Exit Function
				' オリンピック延期の影響で2021年はスポーツの日が7月に。
				If year = 2021 And day = 11 Then IsHoliday = "" : Exit Function
				' 2020年以降は体育の日でなくスポーツの日に
				If year > 2020 And year <> 2021 And moment.DayOfWeek = DayOfWeek.Monday And day > 7 And day < 15 Then IsHoliday = "スポーツの日" : Exit Function
				' 2019/10/22 は即位礼正殿の儀
				If year = 2019 And day = 22 Then IsHoliday = "即位礼正殿の儀" : Exit Function
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
			Case 11
				' 11/3 は文化の日
				If year >= 1948 And day = 3 Then IsHoliday = "文化の日"
				' 11/23 は勤労感謝の日
				If year >= 1948 And day = 23 Then IsHoliday = "勤労感謝の日"
				' 1990年は平成になり天皇即位のため
				If year = 1990 And day = 12 Then IsHoliday = "即位礼正殿の儀"
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
			Case 12
				' 12/23 天皇誕生日。平成の間だけ
				If year >= 1989 And year < 2019 And day = 23 Then IsHoliday = "天皇誕生日"
				If moment.DayOfWeek = DayOfWeek.Monday And year >= 1974 Then If IsHoliday(moment.AddDays(-1)) <> "" Then IsHoliday = "振替休日"
				' 同様に29日から31日も閉庁期間として回避しておきます(諸冨)
				If day = 29 And year >= 1949 Then IsHoliday = "閉庁期間" : Exit Function
				If day = 30 And year >= 1949 Then IsHoliday = "閉庁期間" : Exit Function
				If day = 31 And year >= 1949 Then IsHoliday = "閉庁期間" : Exit Function
		End Select
	End Function


End Class
