Public Class DayPortEvent

    Public Property EventDate As Date

    Public Property Title As String

    Public Property IsAllDay As Boolean

    Public Property StartTime As String

    Public Property EndTime As String

    Public ReadOnly Property SortDateTime As Date

        Get

            If IsAllDay Then
                Return EventDate.Date
            End If

            Return Date.Parse(
                $"{EventDate:yyyy/MM/dd} {StartTime.Substring(0, 2)}:{StartTime.Substring(2, 2)}"
            )

        End Get

    End Property
End Class
