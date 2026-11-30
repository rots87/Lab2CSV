# Graphify

Esta carpeta está reservada para el grafo de conocimiento del proyecto generado con graphify.

## Estado actual

**No se generó graphify en esta iteración.** La carpeta existe como placeholder para mantener la estructura de documentación consistente con el estándar.

## Cómo usar

Cuando se decida generar el grafo:

```bash
# Instalar graphify (si no está instalado)
# Ver documentación de graphify para comandos específicos

# Generar grafo del proyecto
graphify analyze .

# Los archivos generados se colocarán en docs/graphify/
```

El grafo incluye:
- Mapa de dependencias entre archivos y módulos
- Funciones y sus relaciones
- Métricas de complejidad
- God nodes (archivos con mayor acoplamiento)

Ver `docs/architecture.md` para la descripción manual de la arquitectura actual.
