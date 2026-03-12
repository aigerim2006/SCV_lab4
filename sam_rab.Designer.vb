<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class sam_rab
    Inherits System.Windows.Forms.Form

    'Форма переопределяет dispose для очистки списка компонентов.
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

    'Является обязательной для конструктора форм Windows Forms
    Private components As System.ComponentModel.IContainer

    'Примечание: следующая процедура является обязательной для конструктора форм Windows Forms
    'Для ее изменения используйте конструктор форм Windows Form.  
    'Не изменяйте ее в редакторе исходного кода.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblGreeting = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtTime = New System.Windows.Forms.TextBox()
        Me.exit_btn = New System.Windows.Forms.Button()
        Me.btnShow = New System.Windows.Forms.Button()
        Me.clean_btn = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblGreeting
        '
        Me.lblGreeting.AutoSize = True
        Me.lblGreeting.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblGreeting.Location = New System.Drawing.Point(291, 154)
        Me.lblGreeting.Name = "lblGreeting"
        Me.lblGreeting.Size = New System.Drawing.Size(0, 29)
        Me.lblGreeting.TabIndex = 11
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(142, 69)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(395, 29)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Введите текущее время(ЧЧ:ММ):"
        '
        'txtTime
        '
        Me.txtTime.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.txtTime.Location = New System.Drawing.Point(563, 64)
        Me.txtTime.Name = "txtTime"
        Me.txtTime.Size = New System.Drawing.Size(100, 34)
        Me.txtTime.TabIndex = 9
        '
        'exit_btn
        '
        Me.exit_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.exit_btn.Location = New System.Drawing.Point(524, 258)
        Me.exit_btn.Name = "exit_btn"
        Me.exit_btn.Size = New System.Drawing.Size(139, 40)
        Me.exit_btn.TabIndex = 8
        Me.exit_btn.Text = "Выход"
        Me.exit_btn.UseVisualStyleBackColor = True
        '
        'btnShow
        '
        Me.btnShow.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnShow.Location = New System.Drawing.Point(338, 258)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Size = New System.Drawing.Size(143, 39)
        Me.btnShow.TabIndex = 7
        Me.btnShow.Text = "Показать"
        Me.btnShow.UseVisualStyleBackColor = True
        '
        'clean_btn
        '
        Me.clean_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.clean_btn.Location = New System.Drawing.Point(158, 258)
        Me.clean_btn.Name = "clean_btn"
        Me.clean_btn.Size = New System.Drawing.Size(148, 39)
        Me.clean_btn.TabIndex = 6
        Me.clean_btn.Text = "Очистить"
        Me.clean_btn.UseVisualStyleBackColor = True
        '
        'sam_rab
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(744, 352)
        Me.Controls.Add(Me.lblGreeting)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtTime)
        Me.Controls.Add(Me.exit_btn)
        Me.Controls.Add(Me.btnShow)
        Me.Controls.Add(Me.clean_btn)
        Me.Name = "sam_rab"
        Me.Text = "sam_rab"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblGreeting As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtTime As TextBox
    Friend WithEvents exit_btn As Button
    Friend WithEvents btnShow As Button
    Friend WithEvents clean_btn As Button
End Class
