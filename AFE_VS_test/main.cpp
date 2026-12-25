#pragma once
#include <QApplication>

#include "StartWindow.hpp"

/*
* 1 Загрузка данных (частоты и фазы) Work.hpp
* 2 Запуск шагового мотора Work.hpp
* 3 Измерения угла/ перевод в секунды минуты Stepwindow.cpp
* 4 Измерение фазы, наряжения, силы тока StepWindow.cpp
* 5 Анализ измерений Stepwindow.cpp
*/
int main(int argc, char* argv[])
{
    QApplication app(argc, argv);
    QCoreApplication::setApplicationVersion("1.0"); // TODO: автоматическое версионирование
    
    // Задаём стили для элементов интерфейса из файла
    qApp->setStyle(QStyleFactory::create("Fusion"));
    //QFile styleFile(":/style.qss");
    //if (styleFile.open(QFile::ReadOnly | QFile::Text))
    //{
    //    app.setStyleSheet(styleFile.readAll());
    //    styleFile.close();
    //}

    // Раскомментировать для программы монитора
    //Monitoring window{};
    //QCoreApplication::setApplicationName("Монитор");
    //window.show();
    //return app.exec();

    // Раскомментировать для программы тестирования
    StartWindow main{};
    main.show();
    return app.exec();
}
// TODO: автоматическое версионирование,
// TODO: вынести все константы в отдельный файл, чтобы было проще отслеживать и изменять их
// Основная версия В.1.дд.мм.гг