# Notes de session — BankApi (`/api/customers`)

## Ce qui a été fait et validé
* Structure de la solution `BankApi` (`Customers.Api`, `Customers.Tests`) sur `.NET 10` (`net10.0`) avec EF Core (`10.0.0`).
* Modélisation avec `AppDbContext`, entités, `RowVersion` et DTOs (`CustomerDto`, `CreateCustomerRequest`, `UpdateCustomerRequest`, `PagedResult<T>`).
* Tests des endpoints CRUD (`/api/customers`) et des scénarios d'erreur (`400` email invalide, `409` doublon, `404` ID inconnu).
* Initialisation du dépôt Git dans `BankApi` avec `.gitignore` et préparation du commit `feat: customers CRUD API with EF Core`.

## Points de blocage à retravailler
* **Packages NuGet & OpenAPI / Swagger :** alignement des versions EF Core sur `10.0.0`, suppression de `System.Runtime` (`4.3.1`), erreur `IOpenApiMediaType.Example` en lecture seule avec `Swashbuckle.AspNetCore` / `Microsoft.OpenApi`, erreur `ISwaggerProvider` non résolu, et bascules entre Swagger UI et OpenAPI + Scalar.
* **Codes de statut HTTP :** vérifier que les cas d'erreur renvoient systématiquement les bons statuts attendus (`404` sur un GUID inexistant au lieu de `204`, `409` sur doublon, `400` sur entrée invalide).