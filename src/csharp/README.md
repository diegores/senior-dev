🔍 Problemas encontrados e correções:

Chamadas DownloadAsync não aguardadas → agora uso Task.WhenAll.

Concorrência no List<string> → trocado por ConcurrentBag<string>.

Criação de HttpClient em loop → substituído por instância única e reutilizável.

Finalização antes de downloads terminarem → agora espera await Task.WhenAll.

Tratamento de exceções ausente → adicionado try/catch no download.