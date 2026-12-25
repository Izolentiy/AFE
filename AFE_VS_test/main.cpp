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
    
    // Задаём цветовую палитру приложения
    QPalette darkPalette;
    darkPalette.setColor(QPalette::Window, QColor(40, 40, 40));
    darkPalette.setColor(QPalette::WindowText, QColor(255, 255, 255));
    darkPalette.setColor(QPalette::Base, QColor(75, 75, 75));
    darkPalette.setColor(QPalette::AlternateBase, QColor(75, 75, 75));
    darkPalette.setColor(QPalette::ToolTipBase, QColor(75, 75, 75));
    darkPalette.setColor(QPalette::ToolTipText, QColor(255, 255, 255));
    darkPalette.setColor(QPalette::Text, QColor(255, 255, 255));
    darkPalette.setColor(QPalette::Button, QColor(50, 50, 50));
    darkPalette.setColor(QPalette::ButtonText, QColor(255, 255, 255));
    darkPalette.setColor(QPalette::BrightText, QColor(80, 80, 80));
    darkPalette.setColor(QPalette::Link, QColor(75, 75, 75));
    darkPalette.setColor(QPalette::Highlight, QColor(127, 133, 192));
    darkPalette.setColor(QPalette::HighlightedText, QColor(255, 192, 255));
    qApp->setPalette(darkPalette);

    // Задаём стили для элементов интерфейса из файла
    qApp->setStyle(QStyleFactory::create("Fusion"));
    QFile styleFile(":/style.qss");
    if (styleFile.open(QFile::ReadOnly | QFile::Text))
    {
        app.setStyleSheet(styleFile.readAll());
        styleFile.close();
    }

    // Раскомментировать для программы монитора
    //Monitoring window{};
    //QCoreApplication::setApplicationName("Монитор");
    //window.show();
    //return app.exec();

    // Раскомментировать для программы тестирования
    StartWindow main;
    main.show();

    // QApplication::exec() запускает главный цикл обработки событий и должен вызываться один раз
    return app.exec();
}
// TODO: автоматическое версионирование,
// TODO: вынести все константы в отдельный файл, чтобы было проще отслеживать и изменять их
// Основная версия В.1.дд.мм.гг