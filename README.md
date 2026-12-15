# PeriodicIpCheck

Simple app to check if your IP has changed, logging this changes and sending email notifications. 

## Example config file:

```
{
  "ResultsFilePath": "ip_stats.txt",
  "LogFilePath": "ip_stats.log",
  "LogOnlyChanges": true,
  "NotificationEmail": "email_address_to_send_notifications",
  "SmtpServer": "your_smtp_server",
  "SmtpPort": 587,
  "SenderEmail": "your_email_address",
  "SenderPassword": "your_password"
}
```

## Releases

Merging a pull request into `master` automatically creates a release, a Windows executable, and versioned Docker images. The default release version increments the patch number. To select a specific version, include `[version:MAJOR.MINOR.PATCH]` in the pull request title (for example, `[version:1.2.3]`). The requested version must be greater than the current version and must not already have a release tag.
