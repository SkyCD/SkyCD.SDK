using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Sources.Live.Localization;

/// <summary>English message templates used when the host has not installed a localized provider.</summary>
internal sealed class DefaultLiveSourceMessageProvider : ILiveSourceMessageProvider
{
    private static readonly IReadOnlyDictionary<string, string> Templates =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [LiveSourceMessageKeys.SchemeNotSupported] = "The remote protocol '{0}' is not supported.",
            [LiveSourceMessageKeys.AuthenticationFailed] = "{0} authentication failed. Check the user name and password.",
            [LiveSourceMessageKeys.ConnectionFailed] = "Could not connect to the {0} server {1}.",
            [LiveSourceMessageKeys.ListingNotSupported] = "The {0} server did not return a directory listing for '{1}'.",
            [LiveSourceMessageKeys.FtpAuthenticationFailed] = "FTP authentication failed. Check the user name and password.",
            [LiveSourceMessageKeys.FtpConnectionFailed] = "Could not connect to the FTP server {0}.",
            [LiveSourceMessageKeys.FtpListingNotSupported] = "The FTP server did not return a directory listing for '{0}'.",
            [LiveSourceMessageKeys.DirectoryNotFound] = "The remote directory was not found: {0}",
            [LiveSourceMessageKeys.HostKeyUnknown] = "The SSH host key of {0} is unknown. Fingerprint: {1}. Confirm the host key before connecting.",
            [LiveSourceMessageKeys.HostKeyChanged] = "The SSH host key of {0} has changed. Fingerprint: {1}. Confirm or replace the host key entry before connecting.",
            [LiveSourceMessageKeys.CertificateValidationFailed] = "The TLS certificate of {0} could not be validated.",
            [LiveSourceMessageKeys.TlsHandshakeFailed] = "The TLS handshake with {0} failed.",
            [LiveSourceMessageKeys.TlsUpgradeRejected] = "The server {0} rejected the TLS upgrade (AUTH TLS).",
            [LiveSourceMessageKeys.TlsDataProtectionRejected] = "The server {0} rejected the protected data channel (PROT P).",
            [LiveSourceMessageKeys.SmbConnectionFailed] = "Could not connect to the SMB server {0}.",
            [LiveSourceMessageKeys.SmbAuthenticationFailed] = "SMB authentication failed. Check the user name and password.",
            [LiveSourceMessageKeys.SmbListingNotSupported] = "The SMB server did not return a directory listing for '{0}'.",
            [LiveSourceMessageKeys.PortNotSupported] = "The {0} scanner cannot use port {1}. It supports the default port {2}.",
            [LiveSourceMessageKeys.PlatformNotSupported] = "{0} sources are only supported on Windows.",
            [LiveSourceMessageKeys.WebDavConnectionFailed] = "Could not connect to the WebDAV server {0}.",
            [LiveSourceMessageKeys.WebDavAuthenticationFailed] = "WebDAV authentication failed. Check the user name and password.",
            [LiveSourceMessageKeys.WebDavListingNotSupported] = "The WebDAV server did not return a directory listing for '{0}'.",
        };

    public string Get(string key) => Templates.TryGetValue(key, out var template) ? template : key;

    public string Format(string key, params object?[] arguments)
    {
        var template = Get(key);
        if (ReferenceEquals(template, key))
        {
            return key;
        }

        try
        {
            return string.Format(System.Globalization.CultureInfo.InvariantCulture, template, arguments);
        }
        catch (FormatException)
        {
            return template;
        }
    }
}
