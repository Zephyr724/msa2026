# Production Resend email confirmation fix — implementation instruction

## Actual human instruction

> 普通邮箱注册：目前无法完整使用。系统要求确认邮箱，但生产环境没有启用邮件发送服务，因此收不到确认邮件。修复这个问题
>
> 新建分支，这个不会很难吧？
>
> 使用 **Resend HTTPS Email API** 作为生产邮件服务，并保持“登录前必须确认邮箱”。

## Implemented task contract

On a new short-lived fix branch, complete the production email/password
registration path without weakening the accepted Identity confirmation policy.
Keep Development Mailpit delivery, use Resend over HTTPS in Production without
adding a dependency, keep provider secrets out of source and logs, fail closed
on permanently incomplete confirmation-email configuration, add focused tests,
and update the accepted decision and Railway deployment documentation.

Do not change the database schema, cookie/CSRF model, confirmation token
lifetime, account-enumeration behavior, or commit/push/deploy without separate
human approval.
