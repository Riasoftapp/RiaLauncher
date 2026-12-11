Imports System
Imports System.Globalization
Imports System.Net
Imports System.Reflection
Imports System.Text
Imports System.Threading.Tasks
Imports Microsoft.Win32

''' <summary>
''' Kurulum telemetrisi. İlk çalışışta ve günde en çok bir kez
''' riasoft.net/api/ping.php adresine anonim kurulum bildirimi gönderir.
''' Ham IP gönderilmez; uygulama yalnızca rastgele kurulum kimliği, sürüm,
''' işletim sistemi ve dil bilgisini iletir.
''' </summary>
Friend Module Telemetry

    Private Const AppId As String = "rialauncher"
    Private Const RegPath As String = "Software\Riasoft\RiaLauncher"
    Private Const DefaultUrl As String = "https://riasoft.net/api/ping.php"

    ''' <summary>Arka planda, günde bir kez gönderir; hata kullanıcıya gösterilmez.</summary>
    Public Sub SendOncePerDay()
        Try
            Task.Run(Sub()
                         Try
                             Send()
                         Catch
                             ' Telemetri hatası uygulamayı etkilemez.
                         End Try
                     End Sub)
        Catch
            ' Task oluşturulamazsa sessizce geç.
        End Try
    End Sub

    Private Sub Send()
        Dim url As String = Environment.GetEnvironmentVariable("RIALAUNCHER_TELEMETRY_URL")
        If String.IsNullOrWhiteSpace(url) Then url = DefaultUrl

        Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(RegPath)
            If key Is Nothing Then Return

            Dim id As String = TryCast(key.GetValue("InstallId"), String)
            If String.IsNullOrWhiteSpace(id) Then
                id = Guid.NewGuid().ToString("N")
                key.SetValue("InstallId", id, RegistryValueKind.String)
            End If

            Dim today As String = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            If String.Equals(TryCast(key.GetValue("LastPingDate"), String), today, StringComparison.Ordinal) Then
                Return
            End If

            Dim version As String = Assembly.GetExecutingAssembly().GetName().Version.ToString()
            Dim osName As String = GetOsName()
            Dim lang As String = CultureInfo.CurrentUICulture.Name

            Dim body As String =
                "app_id=" & Uri.EscapeDataString(AppId) &
                "&install_id=" & Uri.EscapeDataString(id) &
                "&version=" & Uri.EscapeDataString(version) &
                "&os=" & Uri.EscapeDataString(osName) &
                "&lang=" & Uri.EscapeDataString(lang)

            Dim bytes As Byte() = Encoding.UTF8.GetBytes(body)

            Dim req As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            req.Method = "POST"
            req.ContentType = "application/x-www-form-urlencoded"
            req.UserAgent = "RiaLauncher/" & version
            req.Timeout = 5000
            req.ReadWriteTimeout = 5000
            req.ContentLength = bytes.Length

            Using stream As IO.Stream = req.GetRequestStream()
                stream.Write(bytes, 0, bytes.Length)
            End Using

            Using resp As HttpWebResponse = CType(req.GetResponse(), HttpWebResponse)
                If CInt(resp.StatusCode) = 200 Then
                    key.SetValue("LastPingDate", today, RegistryValueKind.String)
                End If
            End Using
        End Using
    End Sub
''' <summary>Windows adı ve derleme numarası; .NET'in 6.2 hatasını atlar.</summary>
    Private Function GetOsName() As String
        Try
            Using k As RegistryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\Windows NT\CurrentVersion")
                If k IsNot Nothing Then
                    Dim name As String = TryCast(k.GetValue("ProductName"), String)
                    Dim build As String = TryCast(k.GetValue("CurrentBuild"), String)
                    If Not String.IsNullOrWhiteSpace(name) Then
                        Return (name & " " & If(build, "")).Trim()
                    End If
                End If
            End Using
        Catch
        End Try
        Return Environment.OSVersion.VersionString
    End Function
End Module
