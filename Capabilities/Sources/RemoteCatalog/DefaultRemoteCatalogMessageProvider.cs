using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>English message templates used when the host has not installed a localized provider.</summary>
internal sealed class DefaultRemoteCatalogMessageProvider : IRemoteCatalogMessageProvider
{
    private static readonly IReadOnlyDictionary<string, string> Templates =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [RemoteCatalogMessageKeys.SchemeNotSupported] = "The remote protocol '{0}' is not supported.",
            [RemoteCatalogMessageKeys.AuthenticationFailed] = "{0} authentication failed. Check the user name and password.",
            [RemoteCatalogMessageKeys.ConnectionFailed] = "Could not connect to the {0} server {1}.",
            [RemoteCatalogMessageKeys.ListingNotSupported] = "The {0} server did not return a directory listing for '{1}'.",
            [RemoteCatalogMessageKeys.FtpAuthenticationFailed] = "FTP authentication failed. Check the user name and password.",
            [RemoteCatalogMessageKeys.FtpConnectionFailed] = "Could not connect to the FTP server {0}.",
            [RemoteCatalogMessageKeys.FtpListingNotSupported] = "The FTP server did not return a directory listing for '{0}'.",
            [RemoteCatalogMessageKeys.DirectoryNotFound] = "The remote directory was not found: {0}",
            [RemoteCatalogMessageKeys.HostKeyUnknown] = "The SSH host key of {0} is unknown. Fingerprint: {1}. Confirm the host key before connecting.",
            [RemoteCatalogMessageKeys.HostKeyChanged] = "The SSH host key of {0} has changed. Fingerprint: {1}. Confirm or replace the host key entry before connecting.",
            [RemoteCatalogMessageKeys.CertificateValidationFailed] = "The TLS certificate of {0} could not be validated.",
            [RemoteCatalogMessageKeys.TlsHandshakeFailed] = "The TLS handshake with {0} failed.",
            [RemoteCatalogMessageKeys.TlsUpgradeRejected] = "The server {0} rejected the TLS upgrade (AUTH TLS).",
            [RemoteCatalogMessageKeys.TlsDataProtectionRejected] = "The server {0} rejected the protected data channel (PROT P).",
            [RemoteCatalogMessageKeys.SmbConnectionFailed] = "Could not connect to the SMB server {0}.",
            [RemoteCatalogMessageKeys.SmbAuthenticationFailed] = "SMB authentication failed. Check the user name and password.",
            [RemoteCatalogMessageKeys.SmbListingNotSupported] = "The SMB server did not return a directory listing for '{0}'.",
            [RemoteCatalogMessageKeys.PortNotSupported] = "The {0} scanner cannot use port {1}. It supports the default port {2}.",
            [RemoteCatalogMessageKeys.PlatformNotSupported] = "{0} sources are only supported on Windows.",
            [RemoteCatalogMessageKeys.WebDavConnectionFailed] = "Could not connect to the WebDAV server {0}.",
            [RemoteCatalogMessageKeys.WebDavAuthenticationFailed] = "WebDAV authentication failed. Check the user name and password.",
            [RemoteCatalogMessageKeys.WebDavListingNotSupported] = "The WebDAV server did not return a directory listing for '{0}'.",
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
