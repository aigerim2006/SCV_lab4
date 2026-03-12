<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class exercise1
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
        Me.clean_btn = New System.Windows.Forms.Button()
        Me.btnShow = New System.Windows.Forms.Button()
        Me.exit_btn = New System.Windows.Forms.Button()
        Me.txtTime = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblGreeting = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'clean_btn
        '
        Me.clean_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.clean_btn.Location = New System.Drawing.Point(79, 253)
        Me.clean_btn.Name = "clean_btn"
        Me.clean_btn.Size = New System.Drawing.Size(148, 39)
        Me.clean_btn.TabIndex = 0
        Me.clean_btn.Text = "Очистить"
        Me.clean_btn.UseVisualStyleBackColor = True
        '
        'btnShow
        '
        Me.btnShow.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnShow.Location = New System.Drawing.Point(259, 253)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Size = New System.Drawing.Size(143, 39)
        Me.btnShow.TabIndex = 1
        Me.btnShow.Text = "Показать"
        Me.btnShow.UseVisualStyleBackColor = True
        '
        'exit_btn
        '
        Me.exit_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.exit_btn.Location = New System.Drawing.Point(445, 253)
        Me.exit_btn.Name = "exit_btn"
        Me.exit_btn.Size = New System.Drawing.Size(139, 40)
        Me.exit_btn.TabIndex = 2
        Me.exit_btn.Text = "Выход"
        Me.exit_btn.UseVisualStyleBackColor = True
        '
        'txtTime
        '
        Me.txtTime.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.txtTime.Location = New System.Drawing.Point(484, 59)
        Me.txtTime.Name = "txtTime"
        Me.txtTime.Size = New System.Drawing.Size(100, 34)
        Me.txtTime.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(63, 64)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(395, 29)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Введите текущее время(ЧЧ:ММ):"
        '
        'lblGreeting
        '
        Me.lblGreeting.AutoSize = True
        Me.lblGreeting.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblGreeting.Location = New System.Drawing.Point(212, 149)
        Me.lblGreeting.Name = "lblGreeting"
        Me.lblGreeting.Size = New System.Drawing.Size(0, 29)
        Me.lblGreeting.TabIndex = 5
        '
        'exercise1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(708, 350)
        Me.Controls.Add(Me.lblGreeting)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtTime)
        Me.Controls.Add(Me.exit_btn)
        Me.Controls.Add(Me.btnShow)
        Me.Controls.Add(Me.clean_btn)
        Me.Name = "exercise1"
        Me.Text = "exercise1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents clean_btn As Button
    Friend WithEvents btnShow As Button
    Friend WithEvents exit_btn As Button
    Friend WithEvents txtTime As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblGreeting As Label
End Class
