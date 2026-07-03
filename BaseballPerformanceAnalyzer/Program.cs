/* Jeff O'Hara
 * 7/3/20926
 * 
 * This app allows users to enter individual baseball game statistics for players and automatically calculates advanced hitting metrics 
 * such as batting average, on-base percentage, slugging percentage, OPS, total bases, and performance grades. Using a layered architecture 
 * with JSON persistence, the application validates user input, stores player stat lines, and generates detailed statistical reports with 
 * plain-English performance summaries.
 */

using BaseballPerformanceAnalyzer;

AppManager app = new AppManager();
app.Run();