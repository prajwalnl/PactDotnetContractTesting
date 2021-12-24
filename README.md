# Commands

## To run consumer test
```shell
dotnet test --filter DisplayName~ConsumerPactTest
```
## To run provider test
```shell
dotnet test --filter DisplayName~ProviderPactTest
```

## To run both consumer test and provider verification at once:
```shell
dotnet test
```