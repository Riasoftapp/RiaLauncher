Imports System.Reflection
Imports System.Windows.Forms

Public Class AboutForm
    Private Sub AboutForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetFormIcon()
        ApplyLanguage()
    End Sub

    Private Sub ApplyLanguage()
        If Form1.langManager Is Nothing Then Return

        ' Form title
        Me.Text = Form1.langManager.GetText("AboutTitle", "About")

        ' Labels
        lblAppName.Text = Form1.langManager.GetText("AboutAppName", "RiaLauncher")
        lblVersion.Text = GetVersionText()
        lblLicenseStatus.Text = Form1.langManager.GetText("AboutLicenseStatus", "Free for Personal and Commercial use")
        lblFreeUse.Text = Form1.langManager.GetText("AboutFreeUse", "Free for personal use")
        lblCopyright.Text = Form1.langManager.GetText("AboutCopyright", "© 2024-2025 Hikmet Alp Alemdaroğlu")
        lblWebSiteLabel.Text = Form1.langManager.GetText("AboutWebSiteLabel", "Web Site:")
        lblEmailLabel.Text = Form1.langManager.GetText("AboutEmailLabel", "Support Email:")
        llKvkk.Text = Form1.langManager.GetText("AboutKvkk", "KVKK")

        ' Eski/gereksiz etiketleri gizle ve yerlesimi siklastir
        lblFreeUse.Visible = False
        lblCopyright.Visible = False
        lblLicenseStatus.Top = 76
        lblWebSiteLabel.Top = 170
        lblWebSite.Top = 170
        lblEmailLabel.Top = 190
        lblEmail.Top = 190

        ' Buttons
        btnAnaSayfa.Text = Form1.langManager.GetText("AboutBtnAnaSayfa", "Home Page")
        btnLisans.Text = Form1.langManager.GetText("AboutBtnLisans", "License Terms")
        btnKapat.Text = Form1.langManager.GetText("AboutBtnKapat", "Close")
    End Sub

    Private Function GetVersionText() As String
        Dim versionValue As String = Application.ProductVersion

        Try
            Dim asm = Assembly.GetExecutingAssembly()
            Dim asmVersion = asm.GetName().Version
            If asmVersion IsNot Nothing Then
                versionValue = asmVersion.ToString()
            End If
        Catch
        End Try

        Return Form1.langManager.GetText("AboutVersion", "Version {0}").Replace("{0}", versionValue)
    End Function

    Private Sub SetFormIcon()
        Try
            Dim iconPath As String = IO.Path.Combine(Form1.sLogoDir, "winLuncher32x32.ico")
            If IO.File.Exists(iconPath) Then
                Me.Icon = New Drawing.Icon(iconPath)
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub btnAnaSayfa_Click(sender As Object, e As EventArgs) Handles btnAnaSayfa.Click
        Try
            Process.Start("https://riasoft.net/en/rialauncher.html")
        Catch ex As Exception
            Dim msg As String = String.Format(Form1.langManager.GetText("MsgHomePageError", "Home page could not be opened: {0}"), ex.Message)
            MessageBox.Show(msg, Form1.langManager.GetText("MsgError", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnLisans_Click(sender As Object, e As EventArgs) Handles btnLisans.Click
        Using f As New LicenseForm()
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnKapat_Click(sender As Object, e As EventArgs) Handles btnKapat.Click
        Me.Close()
    End Sub

    Private Sub lblWebSite_Click(sender As Object, e As EventArgs) Handles lblWebSite.Click
        Try
            Process.Start("https://riasoft.net/en/rialauncher.html")
        Catch ex As Exception
            Dim msg As String = String.Format(Form1.langManager.GetText("MsgWebSiteError", "Website could not be opened: {0}"), ex.Message)
            MessageBox.Show(msg, Form1.langManager.GetText("MsgError", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lblEmail_Click(sender As Object, e As EventArgs) Handles lblEmail.Click
        Try
            Process.Start("mailto:riasoft.official@gmail.com")
        Catch ex As Exception
            Dim msg As String = String.Format(Form1.langManager.GetText("MsgEmailError", "Email application could not be opened: {0}"), ex.Message)
            MessageBox.Show(msg, Form1.langManager.GetText("MsgError", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lblVersion_Click(sender As Object, e As EventArgs) Handles lblVersion.Click

    End Sub
Private Sub llKvkk_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles llKvkk.LinkClicked
        Try
            Dim lang As String = Form1.langManager.GetCurrentLanguage()
            Dim url As String = If(lang IsNot Nothing AndAlso lang.StartsWith("tr", StringComparison.OrdinalIgnoreCase), "https://riasoft.net/tr/kvkk.html", "https://riasoft.net/en/privacy.html")
            Process.Start(url)
        Catch ex As Exception
            Dim msg As String = String.Format(Form1.langManager.GetText("MsgKvkkError", "Privacy notice could not be opened: {0}"), ex.Message)
            MessageBox.Show(msg, Form1.langManager.GetText("MsgError", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
