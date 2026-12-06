## Templates
### Ntfy
The configuration page includes an **Add Ntfy Destination** button that creates a pre-filled Generic destination.

Webhook URL:
```
https://ntfy.sh

#or

https://yourntfyurl.tld
```

Use the ntfy root URL, not a topic URL. The default preset sends JSON and uses a `NtfyTopic` field with the value `jellyfin`.

Required request headers:
```
Key:
Content-Type

Value:
application/json

Key:
X-Markdown

Value:
true
```

If your ntfy needs authorization headers then add a request header as follows:
```
Key:
Authorization

Value:
Basic <base64encodedpassword>
```

### Fluxer
The configuration page includes an **Add Fluxer Destination** button.

Fluxer webhooks accept the Discord-style webhook message fields used by this plugin, including `content`, `embeds`, `username`, and `avatar_url`. The Fluxer destination additionally provides `allowed_mentions` so the built-in mention setting works correctly.

The webhook URL should be the complete URL copied from the Fluxer channel's Webhooks settings.