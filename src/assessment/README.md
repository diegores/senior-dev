Problemas encontrados e correções:

ArrayList não é thread-safe → trocado para CopyOnWriteArrayList.

BufferedReader não era fechado em caso de erro → usei try-with-resources.

System.out.println antes das threads finalizarem → adicionado awaitTermination.

Exceções mal tratadas → agora com IOException específico.

Possível vazamento de recursos → resolvido com try-with-resources.