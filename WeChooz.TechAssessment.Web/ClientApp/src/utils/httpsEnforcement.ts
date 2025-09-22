export class HttpsEnforcement {
  private static readonly HTTP_PORT = '80';

  private static isDevelopment(): boolean {
    return (import.meta as any).env?.DEV || process.env['NODE_ENV'] === 'development';
  }

  static enforceHttps(): void {
    if (this.isDevelopment()) {
      return;
    }
    const currentProtocol = window.location.protocol;
    const currentHost = window.location.host;
    const currentPath = window.location.pathname + window.location.search + window.location.hash;

    if (currentProtocol === 'https:') {
      return;
    }

    const httpsUrl = `https://${this.normalizeHost(currentHost)}${currentPath}`;
    window.location.replace(httpsUrl);
  }
  private static normalizeHost(host: string): string {

    if (host.endsWith(`:${this.HTTP_PORT}`)) {
      return host.replace(`:${this.HTTP_PORT}`, '');
    }
    return host;
  }
  static isSecureConnection(): boolean {
    return window.location.protocol === 'https:' ||
           window.location.hostname === 'localhost' ||
           window.location.hostname === '127.0.0.1';
  }
  static warnIfInsecure(): void {
    if (!this.isDevelopment() && !this.isSecureConnection()) {

      if ('Notification' in window && Notification.permission === 'granted') {
        new Notification('Security Warning', {
          body: 'This connection is not secure. Please use HTTPS.',
          icon: '/favicon.ico'
        });
      }
    }
  }
  static upgradeUrl(url: string): string {
    if (this.isDevelopment()) {
      return url;
    }

    if (url.startsWith('http://')) {
      return url.replace('http://', 'https://');
    }
    return url;
  }
  static configureFetch(): void {
    if (this.isDevelopment()) {
      return;
    }

    const originalFetch = window.fetch;
    window.fetch = function(input: RequestInfo | URL, init?: RequestInit): Promise<Response> {
      let url: string;
      if (typeof input === 'string') {
        url = HttpsEnforcement.upgradeUrl(input);
      } else if (input instanceof URL) {
        url = HttpsEnforcement.upgradeUrl(input.toString());
      } else if (input instanceof Request) {
        url = HttpsEnforcement.upgradeUrl(input.url);
      } else {
        url = String(input);
      }
      return originalFetch.call(this, url, init);
    };
  }
  static setupCSP(): void {
    if (this.isDevelopment()) {
      return;
    }

    const existingCSP = document.querySelector('meta[http-equiv="Content-Security-Policy"]');
    if (!existingCSP) {
      const meta = document.createElement('meta');
      meta.httpEquiv = 'Content-Security-Policy';
      meta.content = 'upgrade-insecure-requests';
      document.head.appendChild(meta);
    }
  }
  static initialize(): void {

    this.enforceHttps();

    this.warnIfInsecure();

    this.configureFetch();

    this.setupCSP();
  }
}