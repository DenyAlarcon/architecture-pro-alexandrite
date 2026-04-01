# Задание 3.1. Трейсинг с OpenTelemetry и Jaeger

## Что сделано

- Сделал два сервиса на C#: `service-a` и `service-b`.
- У каждого сервиса есть один REST API метод: `GET /`.
- `service-a` вызывает `service-b`.
- В оба сервиса добавил `OpenTelemetry SDK`.
- Трейсы отправляются по `OTLP` в `simplest-collector`, дальше их показывает `Jaeger`.

## Проверка

```bash
minikube image build -t service-a:latest Task3/architecture-alexandrite-k8s-trace-main/services/service-a/
minikube image build -t service-b:latest Task3/architecture-alexandrite-k8s-trace-main/services/service-b/
kubectl apply -f Task3/architecture-alexandrite-k8s-trace-main/k8s/services.yaml
kubectl exec $(kubectl get pods -l app=service-a -o jsonpath='{.items[0].metadata.name}') -- wget -qO- http://service-a:8080
```

Результат вызова:

```text
service-a -> service-b ok
```

Для просмотра трейса:

```bash
kubectl port-forward svc/simplest-query 16686:16686
```

Найденный трейс: `328529d0c4e24f3a770d785bc94cb716`.

## Скриншот

![Jaeger trace](./jaeger-trace.png)
