/// <summary>
/// Interfaz unificada de daño para cualquier entidad que pueda ser dañada en el juego.
/// Requerida para eliminar acoplamientos individuales en proyectiles y áreas de daño.
/// </summary>
public interface IDanable
{
    void RecibirDano(float cantidad);
}
