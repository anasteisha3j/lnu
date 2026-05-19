import os
import sys
import json
import requests
import datetime
import subprocess
from pathlib import Path
import logging

logging.basicConfig(
    level=logging.INFO,
    format='%(asctime)s - %(levelname)s - %(message)s',
    handlers=[
        logging.FileHandler('project_log.txt', encoding='utf-8'),
        logging.StreamHandler()
    ]
)
logger = logging.getLogger(__name__)

class CryptoDataManager:
   
    def __init__(self):
        # self.base_url = "https://api.coingecko.com/api/v3"
        self.base_url="https://api.coingecko.com/api/v3/coins/markets?vs_currency=usd&order=market_cap_desc&per_page=100&page=1&sparkline=false&price_change_percentage=24h"
        self.data_dir = Path("crypto_data")
        self.data_dir.mkdir(exist_ok=True)
    
    def step1_check_data(self):
        logger.info("Крок 1: Перевірка існування поточних даних")
        today = datetime.datetime.now().strftime("%Y-%m-%d")
        expected_file = self.data_dir / f"crypto_{today}.json"
        
        if expected_file.exists():
            logger.info(f"Дані за ({today}) існують: {expected_file}")
            return str(expected_file)
        
        logger.info("Даних за сьогодні не знайдено")
        return None
    
    def step2_fetch_data(self):
        logger.info("Крок 2: Збір нових даних із CoinGecko")
        
        try:
            params = {
                'vs_currency': 'usd',
                'order': 'market_cap_desc',
                'per_page': 50,
                'page': 1,
                'sparkline': 'false',
                'price_change_percentage': '24h'
            }
            
            response = requests.get(
                f"{self.base_url}/coins/markets",
                params=params,
                timeout=30
            )
            response.raise_for_status()
            
            data = response.json()
            
            today = datetime.datetime.now().strftime("%Y-%m-%d")
            filename = f"crypto_{today}.json"
            filepath = self.data_dir / filename
            
            with open(filepath, 'w', encoding='utf-8') as f:
                json.dump(data, f, indent=2, ensure_ascii=False)
            
            logger.info(f"Дані збережено в: {filepath}")
            return str(filepath)
            
        except Exception as e:
            logger.error(f"Помилка: {e}")
            return None

class DataProcessor:    
    def step3_analyze(self, data_file):
        logger.info("Крок 3: Аналіз криптовалют")
        
        try:
            with open(data_file, 'r', encoding='utf-8') as f:
                data = json.load(f)
            
            total_coins = len(data)
            prices = [coin.get('current_price', 0) for coin in data]
            changes = [coin.get('price_change_percentage_24h', 0) for coin in data]
            
            stats = {
                'total': total_coins,
                'avg_price': sum(prices) / len(prices) if prices else 0,
                'max_price': max(prices) if prices else 0,
                'min_price': min(prices) if prices else 0,
                'positive': sum(1 for c in changes if c > 0),
                'negative': sum(1 for c in changes if c < 0),
                'avg_change': sum(changes) / len(changes) if changes else 0
            }
            
            # Log statistics
            logger.info(f"Analyzed {total_coins} coins")
            logger.info(f"  Average price: ${stats['avg_price']:,.2f}")
            logger.info(f"  Max price: ${stats['max_price']:,.2f}")
            logger.info(f"  Min price: ${stats['min_price']:,.2f}")
            logger.info(f"  Positive changes: {stats['positive']}")
            logger.info(f"  Negative changes: {stats['negative']}")
            
            return stats
            
        except Exception as e:
            logger.error(f"Помилка: {e}")
            return None
    
    def step4_prepare_for_cpp(self, data_file, output_file="data_for_cpp.json"):
        logger.info("Крок 4: Підготовка даних для С++")
        
        try:
            with open(data_file, 'r', encoding='utf-8') as f:
                data = json.load(f)
            
            # Спрощена структура для C++
            simplified_data = []
            for coin in data[:50]:  
                simplified = {
                    'symbol': coin['symbol'].upper(),
                    'name': coin['name'],
                    'current_price': coin['current_price'],
                    'price_change_percentage_24h': coin.get('price_change_percentage_24h', 0)
                }
                simplified_data.append(simplified)
            
            with open(output_file, 'w', encoding='utf-8') as f:
                json.dump(simplified_data, f, indent=2)
            
            logger.info(f"Дані для C++ збережені у: {output_file}")
            return output_file
            
        except Exception as e:
            logger.error(f"Помилка: {e}")
            return None

class CppExecutor:
   
    def step5_execute_cpp(self, data_file):
        logger.info("Крок 5: Виконання C++ застосунку")
        
        cpp_executable = "Release/CryptoAnalyzer.exe"
        
        if not os.path.exists(cpp_executable):
            logger.warning(f" C++ exe не знайдено: {cpp_executable}")
            logger.info("  Переконайтесь, що CryptoAnalyzer.exe існує")
            return False
        
        try:
            cmd = [cpp_executable, data_file]

            process = subprocess.Popen(
                cmd,
                creationflags=subprocess.CREATE_NEW_CONSOLE
            )
            
            logger.info(f"C++ застосунок працює")
            return True
            
        except Exception as e:
            logger.error(f"Помилка: {e}")
            return False

class ProjectFinalizer:
    
    def step6_finalize(self, success, data_file):
        logger.info("Крок 6: Узагальнення")
        
        # Створення протоколу виконання
        protocol = {
            'project': 'Crypto Analyzer',
            'timestamp': datetime.datetime.now().isoformat(),
            'status': 'success' if success else 'partial_success',
            'data_file': data_file,
            'steps_completed': {
                'step1': True,
                'step2': data_file is not None,
                'step3': True,
                'step4': True,
                'step5': success,
                'step6': True
            }
        }
        
        protocol_file = "execution_protocol.json"
        with open(protocol_file, 'w', encoding='utf-8') as f:
            json.dump(protocol, f, indent=2)
        
        logger.info(f"Протокол виконання збережено: {protocol_file}")
        
        print("-"*60)
        print(f"Файл даних: {data_file}")
        print(f"Файл логів: project_log.txt")
        print(f"Пртокол: {protocol_file}")
        
        if success:
            print("\nC++ застосунок працює в окремому вікні")
        else:
            print("\nПомилка")
            print("Перевірте project_log.txt щоб дізнатися деталі")
        


def analyze_market(data_file, filter_type="all"):
    """Аналіз ринку"""
    try:
        with open(data_file, 'r', encoding='utf-8') as f:
            all_data = json.load(f)
        
        if filter_type == "winners":
            data = [coin for coin in all_data if coin.get('price_change_percentage_24h', 0) > 0]
            title = "WINNING COINS ANALYSIS"
            filter_desc = "Coins with positive 24h change"
            
        elif filter_type == "losers":
            data = [coin for coin in all_data if coin.get('price_change_percentage_24h', 0) < 0]
            title = "LOSING COINS ANALYSIS"
            filter_desc = "Coins with negative 24h change"
            
        elif filter_type == "price_high":
            data = [coin for coin in all_data if coin.get('current_price', 0) > 100]
            title = "PREMIUM COINS ANALYSIS"
            filter_desc = "Coins priced above $100"
            
        elif filter_type == "price_low":
            data = [coin for coin in all_data if coin.get('current_price', 0) <= 100]
            title = "AFFORDABLE COINS ANALYSIS"
            filter_desc = "Coins priced $100 or less"
            
        else:  
            data = all_data
            title = "ALL COINS ANALYSIS"
            filter_desc = "Complete market overview"
        
        if not data:
            return f"No coins match the filter: {filter_desc}"
        
        #Аналіз відфільтрованих даних
        total_coins = len(data)
        total_all = len(all_data)
        prices = [coin.get('current_price', 0) for coin in data]
        changes = [coin.get('price_change_percentage_24h', 0) for coin in data]
        
        avg_price = sum(prices) / len(prices) if prices else 0
        max_price = max(prices) if prices else 0
        min_price = min(prices) if prices else 0
        positive = sum(1 for c in changes if c > 0)
        negative = sum(1 for c in changes if c < 0)
        
        # топ3 у відфільтрованих даних
        top_coins = sorted(data, key=lambda x: x.get('current_price', 0), reverse=True)[:3]
        
        report = []
        report.append("-" * 60)
        report.append(title)
        report.append(filter_desc)
        report.append("-" * 60)
        report.append(f"Analysis Date: {datetime.datetime.now().strftime('%Y-%m-%d %H:%M:%S')}")
        report.append(f"Filter Applied: {filter_desc}")
        report.append(f"Coins in Analysis: {total_coins} of {total_all} total")
        report.append("-" * 60)
        report.append("KEY STATISTICS:")
        report.append(f"Average Price: ${avg_price:,.2f}")
        report.append(f"Maximum Price: ${max_price:,.2f}")
        report.append(f"Minimum Price: ${min_price:,.2f}")
        report.append(f"Positive Changes (24h): {positive}")
        report.append(f"Negative Changes (24h): {negative}")
        
        if top_coins:
            report.append("-" * 60)
            report.append("TOP 3 IN THIS CATEGORY:")
            for i, coin in enumerate(top_coins, 1):
                change = coin.get('price_change_percentage_24h', 0)
                change_str = f"+{change:.2f}%" if change >= 0 else f"{change:.2f}%"
                report.append(f"{i}. {coin['name']} ({coin['symbol'].upper()})")
                report.append(f"   Price: ${coin['current_price']:,.2f}")
                report.append(f"   24h Change: {change_str}")
        
        report.append("-" * 60)
        
        return "\n".join(report)
        
    except Exception as e:
        return f"Помилка: {str(e)}"



def run_full_scenario():
    data_manager = CryptoDataManager()
    processor = DataProcessor()
    cpp_executor = CppExecutor()
    finalizer = ProjectFinalizer()
    
    success = True
    data_file = None
    
    try:
        # Крок 1
        data_file = data_manager.step1_check_data()
        
        # Крок 2
        if not data_file:
            data_file = data_manager.step2_fetch_data()
            if not data_file:
                logger.error("Помилка")
                success = False
        
        if success and data_file:
            # Крок 3
            processor.step3_analyze(data_file)
            
            # Крок 4
            cpp_data_file = processor.step4_prepare_for_cpp(data_file)
            
            if cpp_data_file:
                # Крок 5
                cpp_success = cpp_executor.step5_execute_cpp(cpp_data_file)
                if not cpp_success:
                    success = False
        
        # Крок 6
        finalizer.step6_finalize(success, data_file)
        
    except KeyboardInterrupt:
        logger.info("Виконання зупинено користувачем")
        finalizer.step6_finalize(False, data_file)
    except Exception as e:
        logger.error(f"Помилка: {e}")
        finalizer.step6_finalize(False, data_file)


if __name__ == "__main__":
    if len(sys.argv) > 1 and sys.argv[1] == "--task":
        import argparse
        parser = argparse.ArgumentParser()
        parser.add_argument('--task', required=True)
        parser.add_argument('--data', required=True)
        parser.add_argument('--filter', default='all')
        args = parser.parse_args()
        
        if args.task == "analysis":
            report = analyze_market(args.data, args.filter)
            print(report)
        else:
            print(f"Unknown task: {args.task}")
    
    elif len(sys.argv) > 1 and sys.argv[1] == "--scenario":
        run_full_scenario()
    
    else:
        run_full_scenario()