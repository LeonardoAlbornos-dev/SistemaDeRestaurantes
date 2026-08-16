using ServidorCentral.Network;

var servidor =
    new TcpServer();

await servidor.IniciarAsync();
