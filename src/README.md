# Senior Developer Technical Assessment – Debugging & Code Review

Este repositório contém a resolução do teste técnico com correções em **Java** e **C#**.

## 🔍 Problemas identificados

### Java
- Uso de `ArrayList` sem sincronização (não thread-safe).
- Recursos (`BufferedReader`) não fechados corretamente.
- `System.out.println` executado antes das threads finalizarem.
- Tratamento genérico de exceções sem clareza.

### C#
- Chamadas assíncronas não aguardadas (`fire-and-forget`).
- Uso incorreto de `List<string>` em ambiente concorrente.
- Criação repetida de `HttpClient` (ineficiente e problemático).
- Falta de tratamento de erros nas requisições.

## ✅ Correções aplicadas
- Java: uso de `CopyOnWriteArrayList`, `try-with-resources`, `awaitTermination` e tratamento adequado de exceções.
- C#: uso de `ConcurrentBag`, `HttpClient` singleton, `Task.WhenAll` e `try/catch`.

## 🚀 Como executar

### Java
```bash
cd java
javac FileProcessor.java
java FileProcessor
