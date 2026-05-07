const { env } = require('process');

const target = env.ASPNETCORE_HTTPS_PORTS
  ? `https://localhost:${env.ASPNETCORE_HTTPS_PORTS}`
  : env.ASPNETCORE_URLS
    ? env.ASPNETCORE_URLS.split(';')[0]
    : 'https://localhost:7230';

module.exports = [
  {
    context: ['/api'],
    target,
    secure: false,
    changeOrigin: true,
    headers: {
      Connection: 'Keep-Alive',
    },
  },
];
