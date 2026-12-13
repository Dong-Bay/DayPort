Imports System.Globalization

Public Class PayDayControl

	Private _owner As MainForm
	' day_x = 請求日を含めた15日後、day_y = 同25日後としています。
	Const WITHOUTCONTRACT = 14
	Const WITHCONTRACT = 24

	Public Sub New(owner As MainForm)

		InitializeComponent()

		_owner = owner

	End Sub

	Private Sub PayDayControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load

		LabelDate.Text = "請求日：" & _owner.SelectedDate.ToString("yyyy/MM/dd(ddd)")
		Call CalculatePayDay()

		tmrCopyMessage.Stop()
		tmrCopyMessage.Interval = 1000
		tmrCopyMessage.Start()

	End Sub


	Public Sub SetSelectedDate(target As Date)

		LabelDate.Text = "請求日：" & target.ToString("yyyy/MM/dd(ddd)")
		Call CalculatePayDay()

	End Sub




	Private Sub CalculatePayDay()
		Dim referenceDate As Date
		referenceDate = _owner.SelectedDate

		If IsHoliday(referenceDate.AddDays(WITHOUTCONTRACT)) <> "" Then
			billingDateWithoutContract.Text = WITHOUTCONTRACT + 1 & "日後⇒ " & referenceDate.AddDays(WITHOUTCONTRACT).ToString("yyyy/MM/dd") & "(祝)"
		Else
			billingDateWithoutContract.Text = WITHOUTCONTRACT + 1 & "日後⇒ " & referenceDate.AddDays(WITHOUTCONTRACT).ToString("yyyy/MM/dd(ddd)")
		End If

		Dim x As Integer = 0
		Do Until IsHoliday(referenceDate.AddDays(WITHOUTCONTRACT + x)) = "" AndAlso referenceDate.AddDays(WITHOUTCONTRACT + x).ToString("ddd") <> "土" AndAlso referenceDate.AddDays(WITHOUTCONTRACT + x).ToString("ddd") <> "日"
			x = x + 1
		Loop
		paymentWithoutContract.Text = "入力値⇒ " & referenceDate.AddDays(WITHOUTCONTRACT + x).ToString("yyyy/MM/dd(ddd)")


		If IsHoliday(referenceDate.AddDays(WITHCONTRACT)) <> "" Then
			billingDateWithContract.Text = WITHCONTRACT + 1 & "日後⇒ " & referenceDate.AddDays(WITHCONTRACT).ToString("yyyy/MM/dd") & "(祝)"
		Else
			billingDateWithContract.Text = WITHCONTRACT + 1 & "日後⇒ " & referenceDate.AddDays(WITHCONTRACT).ToString("yyyy/MM/dd(ddd)")
		End If

		x = 0
		Do Until IsHoliday(referenceDate.AddDays(WITHCONTRACT + x)) = "" AndAlso referenceDate.AddDays(WITHCONTRACT + x).ToString("ddd") <> "土" AndAlso referenceDate.AddDays(WITHCONTRACT + x).ToString("ddd") <> "日"
			x = x + 1
		Loop
		paymentWithContract.Text = "入力値⇒ " & referenceDate.AddDays(WITHCONTRACT + x).ToString("yyyy/MM/dd(ddd)")

	End Sub

	Private Sub LabelDate_Click(sender As Object, e As EventArgs) Handles LabelDate.Click
		Dim copyString As String
		copyString = StringProcessing(LabelDate.Text)
		Clipboard.SetText(copyString)
		copyText.Text = "PayDay:コピー:" & copyString
		tmrCopyMessage.Stop()
		tmrCopyMessage.Interval = 1000
		tmrCopyMessage.Start()

	End Sub

	Private Sub paymentWithoutContract_Click(sender As Object, e As EventArgs) Handles paymentWithoutContract.Click
		Dim copyString As String
		copyString = StringProcessing(paymentWithoutContract.Text)
		Clipboard.SetText(copyString)
		copyText.Text = "PayDay:コピー:" & copyString
		tmrCopyMessage.Stop()
		tmrCopyMessage.Interval = 1000
		tmrCopyMessage.Start()

	End Sub


	Private Sub paymentWithContract_Click(sender As Object, e As EventArgs) Handles paymentWithContract.Click
		Dim copyString As String

		copyString = StringProcessing(paymentWithContract.Text)
		Clipboard.SetText(copyString)
		copyText.Text = "PayDay:コピー:" & copyString
		tmrCopyMessage.Stop()
		tmrCopyMessage.Interval = 1000
		tmrCopyMessage.Start()

	End Sub

	Private Sub tmrCopyMessage_Tick(sender As Object, e As EventArgs) Handles tmrCopyMessage.Tick

		tmrCopyMessage.Stop()
		copyText.Text = ""

	End Sub


	''' <summary>
	''' 新財務システムの日付入力に合わせた形式の文字列を返します。
	''' </summary>
	''' <param name="dayString">文字列。</param>
	''' <returns>元号を意味する数字+和暦の年月日の数字の文字列を返します。コピペ用。</returns>
	Public Function StringProcessing(dayString As String) As String
		Dim culture As CultureInfo = New CultureInfo("ja-JP", True)
		Dim copyDay As Date
		culture.DateTimeFormat.Calendar = New JapaneseCalendar()
		dayString = dayString.Replace("入力値⇒ ", "")
		dayString = dayString.Replace("請求日：", "")
		If dayString.Length > 10 Then
			dayString = dayString.Remove(10)
		End If
		copyDay = DateTime.Parse(dayString)
		StringProcessing = copyDay.ToString("ggyyMMdd", culture)
		StringProcessing = StringProcessing.Replace("令和", "5")
		StringProcessing = StringProcessing.Replace("平成", "4")
		StringProcessing = StringProcessing.Replace("昭和", "3")
		StringProcessing = StringProcessing.Replace("大正", "2")
		StringProcessing = StringProcessing.Replace("明治", "1")
	End Function

End Class
