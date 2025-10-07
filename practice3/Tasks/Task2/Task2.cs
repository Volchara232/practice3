namespace Task2
{
    class Task2
    {
        private static List<float> firstCollection = new List<float> { 1.5f, 2.7f, 3.2f, 4.8f, 5.1f, 6.9f, 7.3f };
        private static Stack<float> secondCollection = new Stack<float> {};//в работе
        public static void FullTask()
        {
            List<float> collect = firstCollection;
            collect = Task2ABC.TaskABC(collect);
            collect = Task2DEF.TaskDEF(collect);
        }
    }
}