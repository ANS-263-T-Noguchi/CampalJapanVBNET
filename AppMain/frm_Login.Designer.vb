<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_Login
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim ShadowEffect1 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect2 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim ShadowEffect3 As GrapeCity.Win.Buttons.ShadowEffect = New GrapeCity.Win.Buttons.ShadowEffect()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_Login))
        Me.LBL_Titile = New GrapeCity.Win.Buttons.GcLabel()
        Me.PNL_Account = New GrapeCity.Win.Containers.GcContainer()
        Me.DSP_ErrorMessage = New GrapeCity.Win.Buttons.GcLabel()
        Me.BTN_Cancel = New GrapeCity.Win.Buttons.GcButton()
        Me.BTN_Login = New GrapeCity.Win.Buttons.GcButton()
        Me.TXT_PassWord = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.TXT_UserId = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.LBL_PassWord = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_UserId = New GrapeCity.Win.Buttons.GcLabel()
        Me.LBL_TITLE = New GrapeCity.Win.Buttons.GcLabel()
        Me.PNL_Account.SuspendLayout()
        CType(Me.TXT_PassWord, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TXT_UserId, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LBL_Titile
        '
        Me.LBL_Titile.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_Titile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_Titile.Font = New System.Drawing.Font("ＭＳ ゴシック", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_Titile.ForeColor = System.Drawing.Color.White
        Me.LBL_Titile.GradientEffect = New GrapeCity.Win.Common.GradientEffect(GrapeCity.Win.Common.GradientStyle.Horizontal, GrapeCity.Win.Common.GradientDirection.NotSet, System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer)), System.Drawing.Color.Green)
        Me.LBL_Titile.Location = New System.Drawing.Point(0, 0)
        Me.LBL_Titile.Name = "LBL_Titile"
        Me.LBL_Titile.ShadowEffect = ShadowEffect1
        Me.LBL_Titile.Size = New System.Drawing.Size(411, 32)
        Me.LBL_Titile.TabIndex = 0
        Me.LBL_Titile.Text = "ログイン情報"
        Me.LBL_Titile.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_Titile.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'PNL_Account
        '
        Me.PNL_Account.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.PNL_Account.Controls.Add(Me.DSP_ErrorMessage)
        Me.PNL_Account.Controls.Add(Me.BTN_Cancel)
        Me.PNL_Account.Controls.Add(Me.LBL_Titile)
        Me.PNL_Account.Controls.Add(Me.BTN_Login)
        Me.PNL_Account.Controls.Add(Me.TXT_PassWord)
        Me.PNL_Account.Controls.Add(Me.TXT_UserId)
        Me.PNL_Account.Controls.Add(Me.LBL_PassWord)
        Me.PNL_Account.Controls.Add(Me.LBL_UserId)
        Me.PNL_Account.Location = New System.Drawing.Point(3, 38)
        Me.PNL_Account.Name = "PNL_Account"
        Me.PNL_Account.Size = New System.Drawing.Size(411, 276)
        Me.PNL_Account.TabIndex = 1
        '
        'DSP_ErrorMessage
        '
        Me.DSP_ErrorMessage.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DSP_ErrorMessage.ForeColor = System.Drawing.Color.Red
        Me.DSP_ErrorMessage.Location = New System.Drawing.Point(9, 217)
        Me.DSP_ErrorMessage.Name = "DSP_ErrorMessage"
        Me.DSP_ErrorMessage.Size = New System.Drawing.Size(396, 52)
        Me.DSP_ErrorMessage.TabIndex = 6
        Me.DSP_ErrorMessage.Text = "Error Message Ｘ１０ＸＸＸＸＸＸＸＸ２０" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ＸＸＸＸＸＸＸＸ３０ＸＸＸＸＸＸＸＸ４０" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ＸＸＸＸＸＸＸＸ５０ＸＸＸＸＸＸＸＸ６０"
        Me.DSP_ErrorMessage.WrapMode = GrapeCity.Win.Common.TextWrapMode.WordWrap
        '
        'BTN_Cancel
        '
        Me.BTN_Cancel.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!)
        Me.BTN_Cancel.Location = New System.Drawing.Point(250, 158)
        Me.BTN_Cancel.Name = "BTN_Cancel"
        Me.BTN_Cancel.Size = New System.Drawing.Size(120, 35)
        Me.BTN_Cancel.TabIndex = 5
        Me.BTN_Cancel.Text = "キャンセル"
        Me.BTN_Cancel.UseVisualStyleBackColor = True
        '
        'BTN_Login
        '
        Me.BTN_Login.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!)
        Me.BTN_Login.Location = New System.Drawing.Point(41, 158)
        Me.BTN_Login.Name = "BTN_Login"
        Me.BTN_Login.Size = New System.Drawing.Size(120, 35)
        Me.BTN_Login.TabIndex = 4
        Me.BTN_Login.Text = "ログイン"
        Me.BTN_Login.UseVisualStyleBackColor = True
        '
        'TXT_PassWord
        '
        Me.TXT_PassWord.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_PassWord.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_PassWord.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.TXT_PassWord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_PassWord.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_PassWord.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_PassWord.Format = "Aa9@"
        Me.TXT_PassWord.HighlightText = True
        Me.TXT_PassWord.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.TXT_PassWord.Location = New System.Drawing.Point(128, 93)
        Me.TXT_PassWord.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.TXT_PassWord.Name = "TXT_PassWord"
        Me.TXT_PassWord.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TXT_PassWord.PasswordRevelationMode = GrapeCity.Win.Editors.PasswordRevelationMode.ShowEyeButton
        Me.TXT_PassWord.Size = New System.Drawing.Size(276, 31)
        Me.TXT_PassWord.TabIndex = 3
        Me.TXT_PassWord.Text = "XXXXXXXX10XXXXXXXX20"
        '
        'TXT_UserId
        '
        Me.TXT_UserId.AcceptsCrLf = GrapeCity.Win.Editors.CrLfMode.Cut
        Me.TXT_UserId.AcceptsTabChar = GrapeCity.Win.Editors.TabCharMode.Cut
        Me.TXT_UserId.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.TXT_UserId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TXT_UserId.ContentAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.TXT_UserId.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.TXT_UserId.Format = "Aa9@"
        Me.TXT_UserId.HighlightText = True
        Me.TXT_UserId.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.TXT_UserId.Location = New System.Drawing.Point(128, 38)
        Me.TXT_UserId.MaxLength = 20
        Me.TXT_UserId.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.TXT_UserId.Name = "TXT_UserId"
        Me.TXT_UserId.Size = New System.Drawing.Size(276, 31)
        Me.TXT_UserId.TabIndex = 2
        Me.TXT_UserId.Text = "XXXXXXXX10XXXXXXXX20"
        '
        'LBL_PassWord
        '
        Me.LBL_PassWord.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_PassWord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_PassWord.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_PassWord.ForeColor = System.Drawing.Color.White
        Me.LBL_PassWord.Location = New System.Drawing.Point(7, 93)
        Me.LBL_PassWord.Name = "LBL_PassWord"
        Me.LBL_PassWord.Size = New System.Drawing.Size(120, 31)
        Me.LBL_PassWord.TabIndex = 1
        Me.LBL_PassWord.Text = "パスワード"
        Me.LBL_PassWord.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_PassWord.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_UserId
        '
        Me.LBL_UserId.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.LBL_UserId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_UserId.Font = New System.Drawing.Font("ＭＳ ゴシック", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LBL_UserId.ForeColor = System.Drawing.Color.White
        Me.LBL_UserId.Location = New System.Drawing.Point(7, 38)
        Me.LBL_UserId.Name = "LBL_UserId"
        Me.LBL_UserId.ShadowEffect = ShadowEffect2
        Me.LBL_UserId.Size = New System.Drawing.Size(120, 31)
        Me.LBL_UserId.TabIndex = 0
        Me.LBL_UserId.Text = "ユーザーID"
        Me.LBL_UserId.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_UserId.TextVAlign = GrapeCity.Win.Common.TextVAlign.Middle
        '
        'LBL_TITLE
        '
        Me.LBL_TITLE.BackColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(210, Byte), Integer))
        Me.LBL_TITLE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LBL_TITLE.Dock = System.Windows.Forms.DockStyle.Top
        Me.LBL_TITLE.Font = New System.Drawing.Font("ＭＳ 明朝", 18.0!, System.Drawing.FontStyle.Bold)
        Me.LBL_TITLE.ForeColor = System.Drawing.SystemColors.Window
        Me.LBL_TITLE.GradientEffect = New GrapeCity.Win.Common.GradientEffect(GrapeCity.Win.Common.GradientStyle.Horizontal, GrapeCity.Win.Common.GradientDirection.NotSet, System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(106, Byte), Integer)), System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(143, Byte), Integer), CType(CType(106, Byte), Integer)))
        Me.LBL_TITLE.Location = New System.Drawing.Point(0, 0)
        Me.LBL_TITLE.Name = "LBL_TITLE"
        Me.LBL_TITLE.Padding = New System.Windows.Forms.Padding(2, 0, 0, 1)
        Me.LBL_TITLE.ShadowEffect = ShadowEffect3
        Me.LBL_TITLE.Size = New System.Drawing.Size(417, 30)
        Me.LBL_TITLE.TabIndex = 275
        Me.LBL_TITLE.Text = "キャンパルジャパン"
        Me.LBL_TITLE.TextHAlign = GrapeCity.Win.Common.TextHAlign.Center
        Me.LBL_TITLE.TextVAlign = GrapeCity.Win.Common.TextVAlign.Top
        '
        'frm_Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(417, 320)
        Me.Controls.Add(Me.LBL_TITLE)
        Me.Controls.Add(Me.PNL_Account)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "frm_Login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ログイン"
        Me.PNL_Account.ResumeLayout(False)
        CType(Me.TXT_PassWord, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TXT_UserId, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LBL_Titile As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents PNL_Account As GrapeCity.Win.Containers.GcContainer
    Friend WithEvents LBL_TITLE As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents TXT_PassWord As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents TXT_UserId As GrapeCity.Win.Editors.GcTextBox
    Friend WithEvents DSP_ErrorMessage As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents BTN_Cancel As GrapeCity.Win.Buttons.GcButton
    Friend WithEvents BTN_Login As GrapeCity.Win.Buttons.GcButton
    Friend WithEvents LBL_PassWord As GrapeCity.Win.Buttons.GcLabel
    Friend WithEvents LBL_UserId As GrapeCity.Win.Buttons.GcLabel
End Class
