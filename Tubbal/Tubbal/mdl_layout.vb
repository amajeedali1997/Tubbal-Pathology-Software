Imports System.Runtime.CompilerServices

''' <summary>
''' Makes the fixed-position screens follow the window size. Every control keeps its designed place
''' and proportions, and text grows or shrinks with the window.
''' </summary>
Module mdl_layout

    Private Const FullScreenWidth As Integer = 1100     ' screens designed at least this wide fill the window
    Private Const DesignWidth As Single = 1166          ' the size the full screens were designed for
    Private Const DesignHeight As Single = 640

    Private ReadOnly layouts As New ConditionalWeakTable(Of Form, ScreenLayout)

    ''' <summary>Fits a screen to the panel it is shown in, now and whenever the panel is resized.</summary>
    Public Sub FitToPanel(screen As Form)
        If TypeOf screen Is frm_dashboard Then
            screen.Dock = DockStyle.Fill
            Return
        End If
        Dim layout As ScreenLayout = Nothing
        If Not layouts.TryGetValue(screen, layout) Then
            StyleTables(screen)
            layout = New ScreenLayout(screen)
            layouts.Add(screen, layout)
        End If
        layout.Fit()
    End Sub

    ''' <summary>Gives every table on a screen the same look, with columns that fill its whole width.</summary>
    Public Sub StyleTables(parent As Control)
        For Each c As Control In parent.Controls
            Dim grid = TryCast(c, DataGridView)
            If grid Is Nothing Then
                If c.HasChildren Then StyleTables(c)
                Continue For
            End If
            Dim isPicker As Boolean = TypeOf parent Is frm_addpatient
            If Not isPicker Then
                ' Same text size as the test list in Add Patient; long text wraps instead of being cut off.
                grid.Font = New Font("Tahoma", 11.25F)
                grid.DefaultCellStyle.Font = grid.Font
                grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                grid.DefaultCellStyle.Padding = New Padding(0, 3, 0, 3)
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells
                grid.ColumnHeadersDefaultCellStyle.Font = grid.Font
                grid.ColumnHeadersDefaultCellStyle.Padding = New Padding(0, 4, 0, 4)
            End If
            grid.BackgroundColor = Color.White
            grid.GridColor = Color.FromArgb(205, 213, 224)
            grid.RowHeadersVisible = False
            grid.EnableHeadersVisualStyles = False
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(63, 81, 181)
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 81, 181)
            ' Striped rows would paint over the colour of a button column.
            If Not grid.Columns.OfType(Of DataGridViewButtonColumn)().Any() Then grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 246, 251)
            For Each col As DataGridViewColumn In grid.Columns
                If Not isPicker AndAlso col.HasDefaultCellStyle Then col.DefaultCellStyle.Font = Nothing
                If TypeOf col Is DataGridViewCheckBoxColumn OrElse col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill OrElse col.Name = "colGroupCount" Then Continue For
                col.FillWeight = col.Width
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            Next
        Next
    End Sub

    Private Class ScreenLayout
        Private ReadOnly screen As Form
        Private ReadOnly designSize As Size
        Private ReadOnly items As New List(Of Item)
        Private WithEvents host As Control
        Private fittedTo As Size

        Public Sub New(screen As Form)
            Me.screen = screen
            designSize = screen.ClientSize
            screen.AutoScaleMode = AutoScaleMode.None
            Collect(screen)
        End Sub

        Private Sub Collect(parent As Control)
            For Each c As Control In parent.Controls
                items.Add(New Item(c))
                ' Only plain containers are opened up; other controls arrange their own contents.
                If c.GetType() Is GetType(Panel) OrElse TypeOf c Is GroupBox Then Collect(c)
            Next
        End Sub

        Public Sub Fit()
            If screen.Parent Is Nothing Then Return
            If host IsNot screen.Parent Then host = screen.Parent
            Dim area As Size = host.ClientSize
            If area.Width < 100 OrElse area.Height < 100 OrElse area = fittedTo Then Return     ' minimised, or no change
            fittedTo = area

            Dim sx As Single, sy As Single
            If designSize.Width >= FullScreenWidth Then
                sx = area.Width / CSng(designSize.Width)
                sy = area.Height / CSng(designSize.Height)
            Else
                ' Small cards keep their shape and sit in the middle.
                sx = Math.Min(area.Width / DesignWidth, area.Height / DesignHeight)
                sx = Math.Min(sx, Math.Min(area.Width / CSng(designSize.Width), area.Height / CSng(designSize.Height)))     ' never larger than the window
                sy = sx
            End If

            screen.SuspendLayout()
            Dim w As Integer = CInt(designSize.Width * sx), h As Integer = CInt(designSize.Height * sy)
            screen.Bounds = New Rectangle((area.Width - w) \ 2, Math.Max(0, (area.Height - h) \ 2), w, h)
            For Each i As Item In items
                i.Apply(sx, sy)
            Next
            screen.ResumeLayout()
        End Sub

        Private Sub host_Resize(sender As Object, e As EventArgs) Handles host.Resize
            If screen.IsDisposed Then
                host = Nothing
            ElseIf screen.Parent Is host Then
                Fit()
            End If
        End Sub
    End Class

    ''' <summary>One control with its designed position, size and font. Always scaled from these, so errors never add up.</summary>
    Private Class Item
        Private ReadOnly control As Control
        Private ReadOnly bounds As Rectangle
        Private ReadOnly font As Font
        Private ReadOnly textFont As Font
        Private ReadOnly columnWidths As New List(Of Integer)
        Private ReadOnly headerFont As Font
        Private ReadOnly headerHeight As Integer
        Private ReadOnly rowHeight As Integer

        Public Sub New(control As Control)
            Me.control = control
            bounds = control.Bounds
            font = control.Font
            Dim button = TryCast(control, Bunifu.Framework.UI.BunifuFlatButton)
            If button IsNot Nothing Then textFont = button.TextFont
            Dim grid = TryCast(control, DataGridView)
            If grid IsNot Nothing Then
                For Each col As DataGridViewColumn In grid.Columns
                    columnWidths.Add(col.Width)
                Next
                headerFont = If(grid.ColumnHeadersDefaultCellStyle.Font, grid.Font)
                headerHeight = grid.ColumnHeadersHeight
                rowHeight = grid.RowTemplate.Height
            End If
        End Sub

        Public Sub Apply(sx As Single, sy As Single)
            Dim s As Single = Math.Min(sx, sy)
            control.Font = Scaled(font, s)
            control.Bounds = New Rectangle(CInt(bounds.X * sx), CInt(bounds.Y * sy), CInt(bounds.Width * sx), CInt(bounds.Height * sy))

            If textFont IsNot Nothing Then DirectCast(control, Bunifu.Framework.UI.BunifuFlatButton).TextFont = Scaled(textFont, s)
            Dim grid = TryCast(control, DataGridView)
            If grid Is Nothing Then Return
            For i As Integer = 0 To columnWidths.Count - 1
                If grid.Columns(i).InheritedAutoSizeMode = DataGridViewAutoSizeColumnMode.None Then grid.Columns(i).Width = CInt(columnWidths(i) * sx)
            Next
            grid.ColumnHeadersDefaultCellStyle.Font = Scaled(headerFont, s)
            If grid.ColumnHeadersHeightSizeMode <> DataGridViewColumnHeadersHeightSizeMode.AutoSize Then grid.ColumnHeadersHeight = Math.Max(20, CInt(headerHeight * s))
            If grid.DefaultCellStyle.Font IsNot Nothing Then grid.DefaultCellStyle.Font = Scaled(font, s)
            grid.RowTemplate.Height = Math.Max(16, CInt(rowHeight * s))
            If grid.AutoSizeRowsMode <> DataGridViewAutoSizeRowsMode.None Then Return      ' rows follow their text
            For Each row As DataGridViewRow In grid.Rows
                row.Height = grid.RowTemplate.Height
            Next
        End Sub

        Private Shared Function Scaled(f As Font, s As Single) As Font
            Return New Font(f.FontFamily, Math.Max(6.0F, f.Size * s), f.Style, f.Unit)
        End Function
    End Class

End Module
