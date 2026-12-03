namespace ListaEnlazada.Logica
{
    public class Nodoo
    {
        public int Dato;
        public Nodoo Siguiente;

        public Nodoo(int dato)//es el constructor principal
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
