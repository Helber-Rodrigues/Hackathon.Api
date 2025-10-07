## README.md
```markdown
# Hackathon.CarteiraDigital - API (.NET 8) - Enxuta


## O que há aqui
API mínima que fornece endpoints com dados mockados de transações (simulando Open Finance), categorização heurística (mock de IA) e insights financeiros.


## Endpoints
- `GET /api/finance/transactions` - lista transações categorizadas
- `GET /api/finance/insight` - retorna um insight financeiro em texto
- `GET /api/finance/profile` - retorna um perfil financeiro (renda, despesas, poupança)


## Como rodar
1. Tenha .NET 8 SDK instalado.
2. Na pasta do projeto, rode:


```bash
dotnet restore
dotnet run
```


3. Acesse `https://localhost:5001/swagger` (desenvolvimento) para testar.


## Próximos passos sugeridos
- Substituir heurística por chamada a LLM (OpenAI/GPT) para categorização e insights.
- Adicionar persistência leve (SQLite ou JSON files).
- Implementar testes unitários e integração com frontend (Angular/React).
```


---


# Observações finais
- A estrutura está pensada para demonstração (hackathon); fácil de estender para chamadas reais ao GPT ou usar ML.NET.
- Se quiser, gero agora um arquivo .zip pronto para download com a estrutura de pastas e arquivos.