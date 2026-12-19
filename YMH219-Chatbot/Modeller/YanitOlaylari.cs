namespace YMH219_Chatbot.Modeller;

/// <summary>
/// Yanıt akışı (streaming) sırasında istemcinin ürettiği olayların ortak tabanı. Arayüz gelen olayın
/// türüne göre (switch ile desen eşleme) ne yapacağına karar verir.
/// </summary>
public abstract record YanitOlayi;

/// <summary>Sunucu yanıtı başlattı; yanıtı veren modelin adı.</summary>
public sealed record YanitBasladi(string Model) : YanitOlayi;

/// <summary>Model, metni yazmadan önce düşünmeye başladı.</summary>
public sealed record DusunmeBasladi() : YanitOlayi;

/// <summary>Yanıt metninin yeni gelen parçası.</summary>
public sealed record MetinParcasi(string Metin) : YanitOlayi;

/// <summary>İstek geçici bir hata nedeniyle başarısız oldu; biraz beklenip yeniden gönderilecek.</summary>
public sealed record YenidenDeneniyor(int Deneme, int EnFazlaDeneme, TimeSpan Bekleme, string Neden) : YanitOlayi;

/// <summary>Yanıt tamamlandı: durma nedeni (ör. end_turn, max_tokens) ve token kullanımı.</summary>
public sealed record YanitBitti(string DurmaNedeni, TokenKullanimi Kullanim) : YanitOlayi;
