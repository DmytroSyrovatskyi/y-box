import React from 'react';
import { useLanguage } from '../locales/LanguageContext';
import { translations } from '../locales/Language';
import './stylesCss/TermsPage.css';

function TermsPage() {
    // --- Localization Hook ---
    const { language } = useLanguage();
    
    // Helper function to get translation or fallback to key
    const translateLabel = (key) => translations[language]?.[key] ?? key;

    return (
        <div className="terms-page-wrapper">
            <div className="terms-container">
                
                {/* Page Title (Translated) */}
                <h1 className="terms-title">{translateLabel('terms_and_conditions')}</h1>
                
                {/* Terms Content (Hardcoded in Polish as per legal requirements) */}
                <div className="terms-content">
                    <h2>REGULAMIN SKLEPU INTERNETOWEGO "Y-BOX"</h2>

                    <h3>§ 1. Postanowienia ogólne</h3>
                    <p>1. Niniejszy Regulamin określa zasady korzystania ze sklepu internetowego Y-BOX, dostępnego pod adresem www.y-box.pl.</p>
                    <p>2. Właścicielem sklepu (zwanym dalej „Sprzedawcą”) jest firma Y-BOX Sp. z o.o.</p>
                    <p>3. Definicje użyte w regulaminie:</p>
                    <ul>
                        <li><strong>Klient:</strong> osoba fizyczna, osoba prawna lub jednostka organizacyjna nieposiadająca osobowości prawnej, która składa Zamówienie w Sklepie.</li>
                        <li><strong>Konsument:</strong> osoba fizyczna dokonująca zakupu niezwiązanego bezpośrednio z jej działalnością gospodarczą lub zawodową.</li>
                        <li><strong>Towar:</strong> produkt prezentowany w Sklepie, mogący być przedmiotem Umowy sprzedaży (np. podzespoły komputerowe, laptopy, urządzenia peryferyjne).</li>
                        <li><strong>Dni robocze:</strong> dni od poniedziałku do piątku z wyłączeniem dni ustawowo wolnych od pracy.</li>
                    </ul>

                    <h3>§ 2. Składanie zamówień i Usługa Montażu PC</h3>
                    <p>1. Zamówienia przyjmowane są poprzez stronę internetową 24 godziny na dobę, 7 dni w tygodniu.</p>
                    <p>2. Informacje o Towarach podane na stronie sklepu stanowią zaproszenie do zawarcia umowy, a nie ofertę w rozumieniu Kodeksu Cywilnego.</p>
                    <p>3. Specjalna usługa „Montaż Komputera”:</p>
                    <ul>
                        <li>Klient ma możliwość zamówienia usługi złożenia komputera z wybranych podzespołów.</li>
                        <li>Sprzedawca zastrzega sobie prawo do weryfikacji kompatybilności wybranych przez Klienta podzespołów. W przypadku stwierdzenia braku kompatybilności technicznej (np. niepasujący procesor do płyty głównej), Sprzedawca skontaktuje się z Klientem w celu zmiany konfiguracji przed realizacją zamówienia.</li>
                        <li>Termin realizacji zamówienia z usługą montażu może ulec wydłużeniu o 1-3 Dni robocze niezbędne na testy obciążeniowe sprzętu.</li>
                    </ul>

                    <h3>§ 3. Ceny i Płatności</h3>
                    <p>1. Ceny Towarów podane są w złotych polskich i zawierają podatek VAT (są cenami brutto).</p>
                    <p>2. Klient może wybrać następujące formy płatności:</p>
                    <ul>
                        <li>Przelew tradycyjny lub natychmiastowy (online).</li>
                        <li>Płatność kartą płatniczą lub BLIK.</li>
                        <li>Płatność przy odbiorze (za pobraniem) – gotówką lub kartą u kuriera.</li>
                        <li>System ratalny lub leasing (dla przedsiębiorców).</li>
                    </ul>
                    <p>3. W przypadku zamówień na niestandardowe stacje robocze o wartości przekraczającej 15 000 PLN, Sprzedawca może wymagać wpłaty zaliczki przed przystąpieniem do realizacji zamówienia.</p>
                    <p>4. Faktury są przesyłane w formie elektronicznej na adres e-mail podany w zamówieniu, na co Klient wyraża zgodę.</p>

                    <h3>§ 4. Dostawa i Odbiór Towaru</h3>
                    <p>1. Dostawa realizowana jest na terytorium Rzeczypospolitej Polskiej.</p>
                    <p>2. Dostępne formy dostawy to: przesyłka kurierska oraz dostawa do automatów paczkowych (Paczkomaty).</p>
                    <p>3. Czas dostawy wynosi zazwyczaj od 1 do 10 Dni roboczych, chyba że w opisie produktu podano inaczej.</p>
                    <p>4. <strong>Ważne:</strong> Podczas odbioru przesyłki Klient powinien sprawdzić jej stan. W przypadku stwierdzenia uszkodzenia opakowania lub taśm zabezpieczających, zaleca się spisanie protokołu szkody w obecności kuriera, co ułatwi proces reklamacji.</p>

                    <h3>§ 5. Prawo odstąpienia od umowy (Zwroty)</h3>
                    <p>1. Konsument ma prawo odstąpić od umowy bez podania przyczyny w terminie 15 dni od momentu objęcia towaru w posiadanie (jest to termin wydłużony względem ustawowych 14 dni, jako dobrowolny gest Y-BOX).</p>
                    <p>2. Aby skorzystać z prawa odstąpienia, Konsument musi złożyć stosowne oświadczenie (np. przez formularz na stronie) i odesłać towar na własny koszt.</p>
                    <p>3. Wyjątki od prawa zwrotu: Prawo odstąpienia od umowy nie przysługuje w odniesieniu do umów, w których przedmiotem świadczenia jest:</p>
                    <ul>
                        <li>Towar nieprefabrykowany, wyprodukowany według specyfikacji Konsumenta (np. komputer z grawerem na obudowie lub specyficznym moddingiem wykonanym na życzenie).</li>
                        <li>Programy komputerowe dostarczane w zapieczętowanym opakowaniu, jeżeli opakowanie zostało otwarte po dostarczeniu (np. system Windows, gry na płytach).</li>
                        <li>Treści cyfrowe (np. klucze do gier, kody ESD), które nie są zapisane na nośniku materialnym, jeśli spełnianie świadczenia rozpoczęło się za zgodą Konsumenta przed upływem terminu do odstąpienia od umowy.</li>
                    </ul>

                    <h3>§ 6. Reklamacje i Gwarancja</h3>
                    <p>1. Sprzedawca ma obowiązek dostarczyć Towar wolny od wad.</p>
                    <p>2. Reklamacje z tytułu niezgodności towaru z umową można składać drogą elektroniczną lub pisemną. Sprzedawca ustosunkuje się do reklamacji w terminie 14 dni.</p>
                    <p>3. Większość produktów w sklepie Y-BOX objęta jest gwarancją producenta. Szczegółowe warunki gwarancji znajdują się w karcie gwarancyjnej dołączonej do produktu.</p>
                    <p>4. Wyłączenia gwarancyjne (Specyfika IT):</p>
                    <ul>
                        <li>Gwarancja oraz rękojmia nie obejmują uszkodzeń mechanicznych powstałych z winy użytkownika.</li>
                        <li>Gwarancja może nie obejmować kart graficznych i podzespołów, które były eksploatowane w sposób niezgodny z przeznaczeniem, w szczególności używanych do kopania kryptowalut (mining) lub pracy pod stałym, maksymalnym obciążeniem w warunkach przemysłowych, chyba że produkt jest do tego dedykowany.</li>
                    </ul>
                    <p>5. Przed oddaniem sprzętu do serwisu (reklamacji), Klient zobowiązany jest do usunięcia haseł, blokad oraz wylogowania się z kont (np. Microsoft, Google), które uniemożliwiają diagnostykę. Zaleca się również wykonanie kopii zapasowej danych, gdyż proces serwisowy może wiązać się z ich utratą.</p>

                    <h3>§ 7. Postanowienia dotyczące Przedsiębiorców (B2B)</h3>
                    <p>1. W przypadku Klientów niebędących Konsumentami (Przedsiębiorców), odpowiedzialność Y-BOX z tytułu rękojmi za wady fizyczne towaru zostaje wyłączona.</p>
                    <p>2. W przypadku stwierdzenia, że zamówienie składane przez podmiot gospodarczy ma na celu dalszą odsprzedaż towaru (handel hurtowy), Sprzedawca ma prawo do anulowania zamówienia.</p>

                    <h3>§ 8. Ochrona Danych Osobowych</h3>
                    <p>1. Administratorem danych osobowych jest Y-BOX Sp. z o.o.</p>
                    <p>2. Dane przetwarzane są w celu realizacji zamówienia, a za odrębną zgodą – w celach marketingowych (Newsletter).</p>
                    <p>3. Klient ma prawo wglądu do swoich danych, ich poprawiania oraz żądania ich usunięcia.</p>
                </div>

                {/* Close Button (Translated) - Closes the browser tab */}
                <button className="back-btn" onClick={() => window.close()}>
                   {translateLabel('close_tab')}
                </button>
            </div>
        </div>
    );
}

export default TermsPage;