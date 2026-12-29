Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.Drawing
Imports System.Drawing.Design
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Windows.Forms
Imports System.Windows.Forms.Design

''' <summary>
''' کنترل انیمیشن Sprite Sheet بر پایه PictureBox (فریم‌ها افقی).
''' فریم‌ها یک‌بار موقع تنظیم SpriteSheet ساخته و کش می‌شوند؛ در هر Tick فقط Image عوض می‌شود.
''' </summary>
<DefaultEvent("FrameChanged")>
<Designer(GetType(SpriteAnimatorDesigner))>
Public Class SpriteAnimator
    Inherits PictureBox

    Private ReadOnly _timer As New System.Windows.Forms.Timer()
    Private ReadOnly _frames As New List(Of Bitmap)
    Private _sheet As Image
    Private _frameWidth As Integer = 80
    Private _frameHeight As Integer = 80
    Private _fps As Integer = 30
    Private _currentFrame As Integer = 0
    Private _autoStart As Boolean = True
    Private _loop As Boolean = True
    Private _animateInDesigner As Boolean = False
    Private _placeholderText As String = "Sprite Sheet Control"
    Private _spriteSheetPath As String = ""

    Public Event FrameChanged As EventHandler
    Public Event AnimationCompleted As EventHandler

#Region "Constructor"

    Public Sub New()
        MyBase.New()
        ' Zoom در PictureBox تصویر را خودش وسط‌چین می‌کند
        SizeMode = PictureBoxSizeMode.Zoom

        _timer.Interval = 1000 \ _fps
        AddHandler _timer.Tick, AddressOf TimerTick
    End Sub

    Protected Overrides ReadOnly Property DefaultSize As Size
        Get
            Return New Size(80, 80)
        End Get
    End Property

#End Region

#Region "Properties"

    <Category("Sprite"), Description("تصویر Sprite Sheet (فریم‌ها افقی)")>
    <DefaultValue(GetType(Image), Nothing)>
    Public Property SpriteSheet As Image
        Get
            Return _sheet
        End Get
        Set(value As Image)
            _sheet = value
            RebuildFrames()
        End Set
    End Property

    ''' <summary>
    ''' آدرس فایلی که از منوی تگ انتخاب شده (فقط برای نمایش؛ خود تصویر در SpriteSheet ذخیره می‌شود)
    ''' </summary>
    <Browsable(False), DefaultValue("")>
    Public Property SpriteSheetPath As String
        Get
            Return _spriteSheetPath
        End Get
        Set(value As String)
            _spriteSheetPath = If(value, "")
        End Set
    End Property

    <Category("Sprite"), Description("عرض هر فریم (پیکسل)")>
    <DefaultValue(32)>
    Public Property FrameWidth As Integer
        Get
            Return _frameWidth
        End Get
        Set(value As Integer)
            _frameWidth = Math.Max(1, value)
            RebuildFrames()
        End Set
    End Property

    <Category("Sprite"), Description("ارتفاع هر فریم (پیکسل)")>
    <DefaultValue(32)>
    Public Property FrameHeight As Integer
        Get
            Return _frameHeight
        End Get
        Set(value As Integer)
            _frameHeight = Math.Max(1, value)
            RebuildFrames()
        End Set
    End Property

    <Category("Sprite"), Description("تعداد فریم در ثانیه")>
    <DefaultValue(25)>
    Public Property FPS As Integer
        Get
            Return _fps
        End Get
        Set(value As Integer)
            _fps = Math.Max(1, Math.Min(1000, value))
            _timer.Interval = Math.Max(1, 1000 \ _fps)
        End Set
    End Property

    <Category("Sprite"), Description("شروع خودکار انیمیشن هنگام اجرا")>
    <DefaultValue(True)>
    Public Property AutoStart As Boolean
        Get
            Return _autoStart
        End Get
        Set(value As Boolean)
            _autoStart = value
        End Set
    End Property

    <Category("Sprite"), Description("تکرار انیمیشن")>
    <DefaultValue(True)>
    Public Property [Loop] As Boolean
        Get
            Return _loop
        End Get
        Set(value As Boolean)
            _loop = value
        End Set
    End Property

    <Category("Sprite"), Description("پخش انیمیشن در Designer (فقط برای پیش‌نمایش)")>
    <DefaultValue(False)>
    Public Property AnimateInDesigner As Boolean
        Get
            Return _animateInDesigner
        End Get
        Set(value As Boolean)
            _animateInDesigner = value
            If DesignMode Then
                If value Then
                    If IsHandleCreated Then Play()
                Else
                    _timer.Stop()
                    _currentFrame = 0
                    Invalidate()
                End If
            End If
        End Set
    End Property

    <Category("Sprite"), Description("متنی که در Designer تا وقتی تصویری بارگذاری نشده نمایش داده می‌شود")>
    <DefaultValue("Sprite Animator")>
    Public Property PlaceholderText As String
        Get
            Return _placeholderText
        End Get
        Set(value As String)
            _placeholderText = value
            Invalidate()
        End Set
    End Property

    <Browsable(False)>
    Public ReadOnly Property FrameCount As Integer
        Get
            Return _frames.Count
        End Get
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CurrentFrame As Integer
        Get
            Return _currentFrame
        End Get
        Set(value As Integer)
            If _frames.Count = 0 Then Return
            _currentFrame = ((value Mod _frames.Count) + _frames.Count) Mod _frames.Count
            ShowFrame()
        End Set
    End Property

    <Browsable(False)>
    Public ReadOnly Property IsPlaying As Boolean
        Get
            Return _timer.Enabled
        End Get
    End Property

#End Region

#Region "Control"

    Public Sub Play()
        If _frames.Count > 1 Then _timer.Start()
    End Sub

    Public Sub [Stop]()
        _timer.Stop()
    End Sub

    Public Sub Restart()
        _currentFrame = 0
        ShowFrame()
        Play()
    End Sub

    Private Sub TimerTick(sender As Object, e As EventArgs)
        If _frames.Count <= 1 Then Return

        _currentFrame += 1
        If _currentFrame >= _frames.Count Then
            If _loop Then
                _currentFrame = 0
            Else
                _currentFrame = _frames.Count - 1
                _timer.Stop()
                ShowFrame()
                RaiseEvent AnimationCompleted(Me, EventArgs.Empty)
                Return
            End If
        End If

        ShowFrame()
        RaiseEvent FrameChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub ShowFrame()
        ' در Design Mode تصویر ست نمی‌شود تا در Designer.vb / resx ذخیره نشود
        If DesignMode Then
            Invalidate()
            Return
        End If
        If _frames.Count = 0 Then Return
        Image = _frames(_currentFrame)
    End Sub

    ''' <summary>
    ''' رسم متن جایگزین و پیش‌نمایش فریم اول، هر دو فقط در Designer (در Image ذخیره نمی‌شود)
    ''' </summary>
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        ' کادر خط‌چین خاکستری در Designer (هم‌سبک Lottie Box)
        If DesignMode Then
            Using pen As New Pen(Color.Gray) With {.DashStyle = DashStyle.Dash}
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1)
            End Using
        End If

        If _frames.Count = 0 Then
            If DesignMode AndAlso Image Is Nothing Then
                TextRenderer.DrawText(e.Graphics, _placeholderText, Font, ClientRectangle, Color.Gray,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                                      TextFormatFlags.SingleLine)
            End If
            Return
        End If

        If Not DesignMode Then Return

        Dim scale = Math.Min(ClientSize.Width / CSng(_frameWidth), ClientSize.Height / CSng(_frameHeight))
        Dim w = CInt(_frameWidth * scale)
        Dim h = CInt(_frameHeight * scale)
        Dim dest As New Rectangle((ClientSize.Width - w) \ 2, (ClientSize.Height - h) \ 2, w, h)
        e.Graphics.DrawImage(_frames(Math.Min(_currentFrame, _frames.Count - 1)), dest)
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        Dim allowed = If(DesignMode, _animateInDesigner, _autoStart)
        If allowed AndAlso Not _timer.Enabled Then Play()
    End Sub

#End Region

#Region "Frames"

    Private Sub RebuildFrames()
        Dim wasPlaying = _timer.Enabled
        _timer.Stop()

        If Not DesignMode Then Image = Nothing
        For Each f In _frames
            f.Dispose()
        Next
        _frames.Clear()
        _currentFrame = 0

        If _sheet IsNot Nothing Then
            Dim count = Math.Max(1, _sheet.Width \ _frameWidth)
            For i = 0 To count - 1
                Dim src As New Rectangle(i * _frameWidth, 0, _frameWidth, _frameHeight)
                If src.Right > _sheet.Width OrElse src.Bottom > _sheet.Height Then Exit For

                Dim bmp As New Bitmap(_frameWidth, _frameHeight, PixelFormat.Format32bppPArgb)
                Using g = Graphics.FromImage(bmp)
                    g.CompositingMode = CompositingMode.SourceCopy
                    g.DrawImage(_sheet, New Rectangle(0, 0, _frameWidth, _frameHeight), src, GraphicsUnit.Pixel)
                End Using
                _frames.Add(bmp)
            Next
        End If

        ' برای پاک شدن پیش‌نمایش قبلی یا نمایش متن جایگزین
        Invalidate()
        ShowFrame()
        If wasPlaying Then Play()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            _timer.Stop()
            _timer.Dispose()
            ' قبل از Dispose فریم‌ها، ارجاع PictureBox به آن‌ها برداشته می‌شود
            If Not DesignMode Then Image = Nothing
            For Each f In _frames
                f.Dispose()
            Next
            _frames.Clear()
        End If
        MyBase.Dispose(disposing)
    End Sub

#End Region

End Class

#Region "Smart Tag"

Friend Class SpriteAnimatorDesigner
    Inherits ControlDesigner

    Private _actionLists As DesignerActionListCollection

    Public Overrides ReadOnly Property ActionLists As DesignerActionListCollection
        Get
            If _actionLists Is Nothing Then
                _actionLists = New DesignerActionListCollection()
                _actionLists.Add(New SpriteAnimatorActionList(Component))
            End If
            Return _actionLists
        End Get
    End Property

End Class

Friend Class SpriteAnimatorActionList
    Inherits DesignerActionList

    Public Sub New(component As IComponent)
        MyBase.New(component)
    End Sub

    <Editor(GetType(SpriteSheetFileEditor), GetType(UITypeEditor))>
    Public Property SpriteSheetPath As String
        Get
            Return DirectCast(Component, SpriteAnimator).SpriteSheetPath
        End Get
        Set(value As String)
            Dim sheet As Image = Nothing
            If Not String.IsNullOrWhiteSpace(value) Then
                ' کپی تصویر تا فایل اصلی قفل نماند
                Using source = Image.FromFile(Path.GetFullPath(value))
                    sheet = New Bitmap(source)
                End Using
            End If
            SetValue("SpriteSheet", sheet)
            SetValue("SpriteSheetPath", value)
        End Set
    End Property

    Public Property SizeMode As PictureBoxSizeMode
        Get
            Return DirectCast(Component, SpriteAnimator).SizeMode
        End Get
        Set(value As PictureBoxSizeMode)
            SetValue("SizeMode", value)
        End Set
    End Property

    ' تغییر از طریق PropertyDescriptor تا Designer آن را ذخیره کند و Undo کار کند
    Private Sub SetValue(propertyName As String, value As Object)
        TypeDescriptor.GetProperties(Component)(propertyName).SetValue(Component, value)
    End Sub

    Public Overrides Function GetSortedActionItems() As DesignerActionItemCollection
        Dim items As New DesignerActionItemCollection()
        items.Add(New DesignerActionHeaderItem("Sprite"))
        items.Add(New DesignerActionPropertyItem("SpriteSheetPath", "SpriteSheet (آدرس فایل):", "Sprite",
                                                 "انتخاب فایل Sprite Sheet"))
        items.Add(New DesignerActionPropertyItem("SizeMode", "SizeMode:", "Sprite"))
        Return items
    End Function

End Class

Friend Class SpriteSheetFileEditor
    Inherits FileNameEditor

    Protected Overrides Sub InitializeDialog(openFileDialog As OpenFileDialog)
        MyBase.InitializeDialog(openFileDialog)
        openFileDialog.Title = "انتخاب Sprite Sheet"
        openFileDialog.Filter = "تصاویر|*.png"
    End Sub

End Class

#End Region